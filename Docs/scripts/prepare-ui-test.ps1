# Готовит тестового пользователя и логинится — без регистрации через сайт,
# поэтому форум не отправляет письмо администратору о новой регистрации.
# Использование: powershell -File prepare-ui-test.ps1 -UserName dsh-ui -Password pass
param(
    [string]$UserName = 'dsh-ui',
    [string]$Password = 'dsh-ui-pass-123',
    [string]$Role = 'Admin',
    [string]$Jar = (Join-Path $env:TEMP 'ui-test.jar'),
    [string]$BaseUrl = 'http://127.0.0.1:5002'
)

$ErrorActionPreference = 'Stop'

$createUser = Join-Path $PSScriptRoot 'create-test-user.ps1'
& powershell -NoProfile -ExecutionPolicy Bypass -File $createUser -UserName $UserName -Password $Password -Role $Role | Out-Null

function Token($html) {
    $m = [regex]::Match($html, 'name="__RequestVerificationToken"[^>]*value="([^"]+)"')
    if ($m.Success) { return $m.Groups[1].Value } else { return '' }
}

Remove-Item $Jar -ErrorAction SilentlyContinue

$logon = (& curl.exe -sS -c $Jar "$BaseUrl/members/logon") -join "`n"
$token = Token $logon
$body = "UserName=$UserName&Password=$Password&__RequestVerificationToken=$([uri]::EscapeDataString($token))"
$code = & curl.exe -sS -b $Jar -c $Jar -o NUL -w '%{http_code}' --max-time 60 -X POST -H 'Content-Type: application/x-www-form-urlencoded' --data $body "$BaseUrl/members/logon"

Write-Host "пользователь $UserName создан, вход: $code (письма не отправлялись)"
