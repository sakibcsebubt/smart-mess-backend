# Runs on the server, as the deployment user. Puts an uploaded version live and goes back to the old one if it does not start.
param([Parameter(Mandatory)] [ValidateSet('api', 'web')] [string] $App)
$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$live = "$root\$App"; $staging = "$root\staging\$App"; $previous = "$root\previous\$App"; $zip = "$root\incoming\$App.zip"
$settings = Get-Content "$root\settings.json" -Raw | ConvertFrom-Json
$address = if ($App -eq 'api') { "http://127.0.0.1:$($settings.apiPort)/health" } else { "http://$($settings.webHost)/login" }

function Copy-Folder($from, $to) {
    robocopy $from $to /MIR /XF app_offline.htm /R:20 /W:1 /NFL /NDL /NJH /NJS /NP | Out-Null
    if ($LASTEXITCODE -ge 8) { throw "Copying to $to failed ($LASTEXITCODE)." }
}
function Switch-To($folder) {
    # IIS stops the app while this file exists, which also releases its files.
    Set-Content "$live\app_offline.htm" '<!doctype html><meta charset="utf-8"><title>Smart Mess</title><p>Smart Mess is being updated. Please try again in a minute.</p>' -Encoding ascii
    Start-Sleep 3
    try { Copy-Folder $folder $live } finally { Remove-Item "$live\app_offline.htm" -Force }
}
function Test-App {
    foreach ($i in 1..30) {
        $code = curl.exe -s -k -L -o NUL -w '%{http_code}' --max-time 10 --resolve "$($settings.webHost):80:127.0.0.1" --resolve "$($settings.webHost):443:127.0.0.1" $address
        if ($code -eq '200') { return $true }
        Start-Sleep 2
    }
    Write-Host "Last answer of ${address}: $code"
    return $false
}

if (Test-Path $staging) { Remove-Item $staging -Recurse -Force }
Expand-Archive $zip $staging
if (-not (Test-Path "$staging\web.config")) { throw 'The uploaded version is incomplete. Nothing was changed.' }
$hadVersion = Test-Path "$live\web.config"
if ($hadVersion) { Copy-Folder $live $previous }

Switch-To $staging
if (Test-App) { Write-Host "$App is live."; Remove-Item $zip, $staging -Recurse -Force; exit 0 }
if ($hadVersion) { Switch-To $previous; Write-Host "The new version did not start. The previous version is live again: $(Test-App)" }
else { Write-Host 'The first version did not start. See the Windows event log (Application).' }
exit 1
