# Логинится тестовым админом и печатает cookie для CDP.
# Пользователь создаётся напрямую в базе (без регистрации через сайт), поэтому письма не уходят.
$ErrorActionPreference = 'Stop'

$base = 'http://127.0.0.1:5002'
$jar = Join-Path $env:TEMP 'editor-test.jar'
$user = 'dsh-editor'
$pass = 'local-test-only'  # пароль временного пользователя на локальном стенде

$createUser = Join-Path $PSScriptRoot 'create-test-user.ps1'
& powershell -NoProfile -ExecutionPolicy Bypass -File $createUser -UserName $user -Password $pass -Role 'Admin' | Out-Null

function Get-Token($html) {
    $m = [regex]::Match($html, 'name="__RequestVerificationToken"[^>]*value="([^"]+)"')
    if ($m.Success) { return $m.Groups[1].Value } else { return '' }
}
function Get-Html($url) { return (& curl.exe -sS -b $jar -c $jar --max-time 60 $url) -join "`n" }

Remove-Item $jar -ErrorAction SilentlyContinue

$logon = Get-Html "$base/members/logon"
$token = Get-Token $logon
$body = "UserName=$user&Password=$pass&__RequestVerificationToken=$([uri]::EscapeDataString($token))"
& curl.exe -sS -b $jar -c $jar -o NUL --max-time 60 -X POST -H 'Content-Type: application/x-www-form-urlencoded' --data $body "$base/members/logon"

Write-Output '=== cookie jar ==='
Get-Content $jar | Where-Object { $_.Trim() -ne '' } | ForEach-Object { "  $_" }
