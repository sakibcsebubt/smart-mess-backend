# Run once as administrator, after both sites have a certificate. From then on http:// always goes to https://.
$ErrorActionPreference = 'Stop'
Import-Module WebAdministration
$appcmd = "$env:windir\System32\inetsrv\appcmd.exe"
foreach ($site in 'smart-mess-api', 'smart-mess-web') {
    if (-not (Get-WebBinding -Name $site -Protocol https)) { throw "$site has no https binding yet. Create the certificate first." }
}
foreach ($site in 'smart-mess-api', 'smart-mess-web') {
    & $appcmd set config -section:system.applicationHost/sites "/[name='$site'].hsts.enabled:True" "/[name='$site'].hsts.max-age:2592000" "/[name='$site'].hsts.redirectHttpToHttps:True" /commit:apphost
    if ($LASTEXITCODE -ne 0) { throw "Could not change $site." }
}
