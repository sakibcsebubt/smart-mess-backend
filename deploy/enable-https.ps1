# Run once as administrator, after both sites have a certificate.
# The web app then always goes to https://, and the API no longer answers on public http://.
$ErrorActionPreference = 'Stop'
Import-Module WebAdministration
foreach ($site in 'smart-mess-api', 'smart-mess-web') {
    if (-not (Get-WebBinding -Name $site -Protocol https)) { throw "$site has no https binding yet. Create the certificate first. Nothing was changed." }
}
& "$env:windir\System32\inetsrv\appcmd.exe" set config -section:system.applicationHost/sites "/[name='smart-mess-web'].hsts.enabled:True" "/[name='smart-mess-web'].hsts.max-age:2592000" "/[name='smart-mess-web'].hsts.redirectHttpToHttps:True" /commit:apphost
if ($LASTEXITCODE -ne 0) { throw 'Could not turn on the redirect to https.' }
Get-WebBinding -Name smart-mess-api -Protocol http | Where-Object { $_.bindingInformation -notlike '127.0.0.1:*' } | Remove-WebBinding
Write-Host 'HTTPS is on for both sites.'
