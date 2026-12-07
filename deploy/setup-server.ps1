<#
Prepares a Windows machine with IIS for Smart Mess. Run it once, in PowerShell as administrator.
It only adds its own sites, app pools, folder, database and user. Existing IIS sites and databases are not changed.

  .\setup-server.ps1 -SqlInstance "localhost\SQLEXPRESS"
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory)] [string] $SqlInstance,
    [string] $WebHost = 'mess.concernsoft.com',
    [string] $ApiHost = 'api-mess.concernsoft.com',
    [string] $Root = 'C:\Sites\smart-mess',
    [string] $Database = 'smart_mess',
    [int] $SshPort = 0,
    [securestring] $OwnerPassword
)
$ErrorActionPreference = 'Stop'
$deployUser = 'messdeploy'
$appcmd = "$env:windir\System32\inetsrv\appcmd.exe"

function Step($text) { Write-Host "`n== $text" -ForegroundColor Green }
function Invoke-Native([scriptblock] $command) { $out = & $command; if ($LASTEXITCODE -ne 0) { throw "Command failed ($LASTEXITCODE): $command`n$out" }; $out }

Step 'Checking what is installed'
$admin = ([Security.Principal.WindowsPrincipal][Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole('Administrators')
$node = "$env:ProgramFiles\nodejs\node.exe"
$missing = @()
if (-not $admin) { $missing += 'Run PowerShell as administrator.' }
if (-not (Test-Path $appcmd)) { $missing += 'IIS is not installed.' }
if (-not (Test-Path "$env:ProgramFiles\IIS\Asp.Net Core Module\V2\aspnetcorev2.dll") -or -not (Test-Path "$env:ProgramFiles\dotnet\shared\Microsoft.AspNetCore.App\10.*")) { $missing += 'Install the .NET 10 Hosting Bundle: https://dotnet.microsoft.com/download/dotnet/10.0' }
if (-not (Test-Path $node)) { $missing += 'Install Node.js 24 (LTS) for all users: https://nodejs.org' }
$sac = (Get-ItemProperty 'HKLM:\SYSTEM\CurrentControlSet\Control\CI\Policy' -ErrorAction SilentlyContinue).VerifiedAndReputablePolicyState
if ($sac -eq 1) { $missing += 'Smart App Control is on. It blocks programs that are not signed, so the API cannot start on this machine.' }
if ($missing) { $missing | ForEach-Object { Write-Warning $_ }; throw 'Fix the points above and run this script again. Nothing was changed.' }

# An SSH server that somebody already configured is left alone.
$sshConfig = "$env:ProgramData\ssh\sshd_config"
if ((Test-Path $sshConfig) -and -not (Select-String -Path $sshConfig -SimpleMatch '# Smart Mess' -Quiet)) { throw "OpenSSH Server is already configured on this machine ($sshConfig). This script does not change it. Nothing was changed." }

Import-Module WebAdministration
foreach ($name in $WebHost, $ApiHost) {
    if (Get-WebBinding | Where-Object { $_.bindingInformation -like "*:$name" -and $_.ItemXPath -notmatch "smart-mess" }) { throw "Another IIS site already uses $name. Nothing was changed." }
}
if (-not $OwnerPassword) { $OwnerPassword = Read-Host 'Choose a password for the mess owner account "owner" (at least 8 characters)' -AsSecureString }
$ownerPlain = [Net.NetworkCredential]::new('', $OwnerPassword).Password
if ($ownerPlain.Length -lt 8) { throw 'The owner password needs at least 8 characters. Nothing was changed.' }

Step 'Creating folders and sites'
foreach ($folder in 'api', 'web', 'files', 'logs', 'incoming', 'staging', 'previous') { New-Item -ItemType Directory -Force "$Root\$folder" | Out-Null }
foreach ($site in @{ Name = 'smart-mess-api'; Folder = 'api'; HostName = $ApiHost }, @{ Name = 'smart-mess-web'; Folder = 'web'; HostName = $WebHost }) {
    if (-not (Test-Path "IIS:\AppPools\$($site.Name)")) { New-WebAppPool $site.Name | Out-Null }
    Set-ItemProperty "IIS:\AppPools\$($site.Name)" managedRuntimeVersion ''
    Set-ItemProperty "IIS:\AppPools\$($site.Name)" startMode AlwaysRunning
    Set-ItemProperty "IIS:\AppPools\$($site.Name)" processModel.idleTimeout ([TimeSpan]::Zero)
    if (-not (Test-Path "IIS:\Sites\$($site.Name)")) { New-Website -Name $site.Name -PhysicalPath "$Root\$($site.Folder)" -HostHeader $site.HostName -Port 80 -ApplicationPool $site.Name | Out-Null }
}

# The web app reaches the API through this address, which other machines cannot open.
$local = Get-WebBinding -Name smart-mess-api | Where-Object { $_.bindingInformation -like '127.0.0.1:*' } | Select-Object -First 1
if ($local) { $apiPort = [int]$local.bindingInformation.Split(':')[1] }
else {
    $used = (Get-NetTCPConnection -State Listen).LocalPort + (Get-WebBinding | ForEach-Object { $_.bindingInformation.Split(':')[-2] })
    $apiPort = 5260..5399 | Where-Object { $_ -notin $used } | Select-Object -First 1
    New-WebBinding -Name smart-mess-api -IPAddress 127.0.0.1 -Port $apiPort
}

Step 'Creating the database'
# The API signs in to SQL Server as its own app pool, so there is no database password to store.
$sql = @"
IF DB_ID(N'$Database') IS NULL CREATE DATABASE [$Database];
IF SUSER_ID(N'IIS APPPOOL\smart-mess-api') IS NULL CREATE LOGIN [IIS APPPOOL\smart-mess-api] FROM WINDOWS;
"@
$sqlUser = "IF USER_ID(N'IIS APPPOOL\smart-mess-api') IS NULL CREATE USER [IIS APPPOOL\smart-mess-api] FOR LOGIN [IIS APPPOOL\smart-mess-api]; ALTER ROLE db_owner ADD MEMBER [IIS APPPOOL\smart-mess-api];"
foreach ($batch in @{ Db = 'master'; Text = $sql }, @{ Db = $Database; Text = $sqlUser }) {
    $connection = [Data.SqlClient.SqlConnection]::new("Server=$SqlInstance;Database=$($batch.Db);Integrated Security=True;TrustServerCertificate=True")
    $connection.Open()
    try { $command = $connection.CreateCommand(); $command.CommandText = $batch.Text; [void]$command.ExecuteNonQuery() } finally { $connection.Dispose() }
}

Step 'Saving the settings'
# Kept in the IIS configuration, which only administrators can read. Deployments never touch it.
function Get-PoolVariables($pool) { (Get-WebConfiguration -PSPath 'MACHINE/WEBROOT/APPHOST' -Filter "system.applicationHost/applicationPools/add[@name='$pool']/environmentVariables/add").name }
function Add-PoolVariable($pool, $name, $value) { Add-WebConfigurationProperty -PSPath 'MACHINE/WEBROOT/APPHOST' -Filter "system.applicationHost/applicationPools/add[@name='$pool']/environmentVariables" -Name '.' -Value @{ name = $name; value = $value } }
if ('API_URL' -notin (Get-PoolVariables 'smart-mess-web')) { Add-PoolVariable 'smart-mess-web' 'API_URL' "http://127.0.0.1:$apiPort" }
if ('Jwt__Secret' -notin (Get-PoolVariables 'smart-mess-api')) {
    $bytes = New-Object byte[] 48
    $random = [Security.Cryptography.RandomNumberGenerator]::Create()
    $random.GetBytes($bytes)
    $values = [ordered]@{
        ConnectionStrings__Default         = "Server=$SqlInstance;Database=$Database;Trusted_Connection=True;TrustServerCertificate=True"
        Jwt__Secret                        = [Convert]::ToBase64String($bytes)
        Owner__Password                    = $ownerPlain
        Files__Path                        = "$Root\files"
        Serilog__WriteTo__1__Args__path    = "$Root\logs\api-.log"
    }
    foreach ($key in $values.Keys) { Add-PoolVariable 'smart-mess-api' $key $values[$key] }
}
else { Write-Host 'Already saved earlier, kept as they are.' }

Step 'Creating the deployment user'
$random = [Security.Cryptography.RandomNumberGenerator]::Create(); $bytes = New-Object byte[] 32; $random.GetBytes($bytes)
$unused = ConvertTo-SecureString ([Convert]::ToBase64String($bytes) + 'aA1!') -AsPlainText -Force # Nobody knows it. Sign-in works with the key only.
if (-not (Get-LocalUser $deployUser -ErrorAction SilentlyContinue)) {
    New-LocalUser $deployUser -Password $unused -PasswordNeverExpires -UserMayNotChangePassword -Description 'Publishes Smart Mess from GitHub' | Out-Null
}
$users = (Get-LocalGroup -SID S-1-5-32-545).Name
if (-not (Get-LocalGroupMember $users | Where-Object Name -like "*\$deployUser")) { Add-LocalGroupMember $users $deployUser }

foreach ($folder in 'api', 'web', 'incoming', 'staging', 'previous') { Invoke-Native { icacls "$Root\$folder" /grant "${deployUser}:(OI)(CI)M" /Q } | Out-Null }
Invoke-Native { icacls "$Root\api" /grant 'IIS APPPOOL\smart-mess-api:(OI)(CI)RX' /Q } | Out-Null
Invoke-Native { icacls "$Root\web" /grant 'IIS APPPOOL\smart-mess-web:(OI)(CI)RX' /Q } | Out-Null
foreach ($folder in 'files', 'logs') { Invoke-Native { icacls "$Root\$folder" /inheritance:r /grant '*S-1-5-32-544:(OI)(CI)F' '*S-1-5-18:(OI)(CI)F' 'IIS APPPOOL\smart-mess-api:(OI)(CI)M' /Q } | Out-Null }

Copy-Item "$PSScriptRoot\publish.ps1" "$Root\publish.ps1" -Force
@{ apiPort = $apiPort; webHost = $WebHost } | ConvertTo-Json | Set-Content "$Root\settings.json" -Encoding ascii
foreach ($file in 'publish.ps1', 'settings.json') { Invoke-Native { icacls "$Root\$file" /inheritance:r /grant '*S-1-5-32-544:F' '*S-1-5-18:F' "${deployUser}:RX" /Q } | Out-Null }

Step 'Setting up SSH'
if (-not (Get-Service sshd -ErrorAction SilentlyContinue)) { Add-WindowsCapability -Online -Name 'OpenSSH.Server~~~~0.0.1.0' | Out-Null }
if (Test-Path $sshConfig) { $SshPort = [int](Select-String -Path $sshConfig -Pattern '^Port (\d+)').Matches[0].Groups[1].Value }
elseif ($SshPort -eq 0) {
    $used = (Get-NetTCPConnection -State Listen).LocalPort
    $SshPort = 22022..22099 | Where-Object { $_ -notin $used } | Select-Object -First 1
}
New-Item -ItemType Directory -Force "$env:ProgramData\ssh" | Out-Null
@"
# Smart Mess: only the deployment user, only with its key.
Port $SshPort
AllowUsers $deployUser
PubkeyAuthentication yes
PasswordAuthentication no
KbdInteractiveAuthentication no
AllowTcpForwarding no
AuthorizedKeysFile __PROGRAMDATA__/ssh/smart-mess-keys
Subsystem sftp sftp-server.exe
"@ | Set-Content $sshConfig -Encoding ascii

$keyFile = "$Root\github-deploy-key.txt"
$authorized = "$env:ProgramData\ssh\smart-mess-keys"
if (-not (Test-Path $authorized)) {
    # Through cmd, because Windows PowerShell drops the empty passphrase.
    Invoke-Native { cmd /c "ssh-keygen -q -t ed25519 -N """" -C github-deploy -f ""$keyFile""" } | Out-Null
    "restrict $(Get-Content "$keyFile.pub")" | Set-Content $authorized -Encoding ascii
    Remove-Item "$keyFile.pub"
    Invoke-Native { icacls $keyFile /inheritance:r /grant '*S-1-5-32-544:F' '*S-1-5-18:F' /Q } | Out-Null
}
# sshd reads the keys as the system account and refuses files that others can change.
Invoke-Native { icacls $authorized /inheritance:r /grant '*S-1-5-32-544:F' '*S-1-5-18:F' /Q } | Out-Null
Set-Service sshd -StartupType Automatic
Restart-Service sshd
if (-not (Get-NetFirewallRule -Name smart-mess-ssh -ErrorAction SilentlyContinue)) { New-NetFirewallRule -Name smart-mess-ssh -DisplayName "Smart Mess deployment (SSH $SshPort)" -Direction Inbound -Protocol TCP -LocalPort $SshPort -Action Allow | Out-Null }
if (-not (Get-NetFirewallRule -Name smart-mess-web -ErrorAction SilentlyContinue)) { New-NetFirewallRule -Name smart-mess-web -DisplayName 'Smart Mess web (80, 443)' -Direction Inbound -Protocol TCP -LocalPort 80, 443 -Action Allow | Out-Null }

$hostKey = (Get-Content "$env:ProgramData\ssh\ssh_host_ed25519_key.pub").Split(' ')[0..1] -join ' '
Step 'Done. Enter these values in GitHub (Settings > Environments > production), in both repositories'
Write-Host "SSH_PORT      $SshPort"
Write-Host "SSH_HOST_KEY  $hostKey"
Write-Host "SSH_HOST      the public IP address of this machine"
Write-Host "SSH_KEY       the whole content of $keyFile"
Write-Host "`nDelete $keyFile after you have copied it. Forward ports 80, 443 and $SshPort from the router to this machine."
