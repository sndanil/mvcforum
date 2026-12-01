# Обновляет локальную базу mvcforum данными с Linux-хоста.
#
#   .\refresh-test-stand.ps1
#
# Делает: pg_dump на Linux -> scp -> pg_restore в локальный PostgreSQL.
# Текущая локальная база сохраняется в mvcforum_local_backup.dump рядом со скриптом.

param(
    [string]$Remote = 'danil@192.168.0.65',
    [string]$Key = "$env:USERPROFILE\.ssh\id_ed25519_dsh",
    [string]$PgBin = 'C:\Program Files\PostgreSQL\18\bin',
    [string]$DbName = 'mvcforum',
    [string]$DbUser = 'mvcforum',
    [string]$DbPassword = 'mvcforum'
)

$ErrorActionPreference = 'Stop'
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$dump = Join-Path $here 'mvcforum_linux.dump'
$backup = Join-Path $here 'mvcforum_local_backup.dump'
$remoteDump = '/tmp/mvcforum_linux.dump'

Write-Host '1/4 дамп на Linux-хосте…' -ForegroundColor Cyan
& ssh.exe -o BatchMode=yes -i $Key $Remote "sudo -u postgres pg_dump -Fc -d $DbName -f $remoteDump"
if ($LASTEXITCODE -ne 0) { throw 'pg_dump на хосте завершился с ошибкой' }

Write-Host '2/4 копирование дампа…' -ForegroundColor Cyan
& scp.exe -o BatchMode=yes -i $Key "${Remote}:$remoteDump" $dump
if ($LASTEXITCODE -ne 0) { throw 'scp завершился с ошибкой' }

$env:PGPASSWORD = $DbPassword
$env:PGCLIENTENCODING = 'UTF8'

Write-Host '3/4 резервная копия текущей локальной базы…' -ForegroundColor Cyan
& "$PgBin\pg_dump.exe" -U $DbUser -h 127.0.0.1 -d $DbName -Fc -f $backup

Write-Host '4/4 восстановление…' -ForegroundColor Cyan
$restoreLog = Join-Path $here 'restore.log'
& "$PgBin\pg_restore.exe" -U $DbUser -h 127.0.0.1 -d $DbName --clean --if-exists --no-owner --no-acl -v $dump 2>&1 |
    Out-File -FilePath $restoreLog -Encoding utf8

$errors = Select-String -Path $restoreLog -Pattern 'error:' -CaseSensitive:$false
if ($errors) {
    Write-Host "pg_restore сообщил об ошибках ($($errors.Count)), подробности в $restoreLog" -ForegroundColor Yellow
    $errors | Select-Object -First 10 | ForEach-Object { Write-Host "  $($_.Line.Trim())" }
} else {
    Write-Host 'восстановление без ошибок' -ForegroundColor Green
}

Write-Host 'проверка:' -ForegroundColor Cyan
& "$PgBin\psql.exe" -U $DbUser -h 127.0.0.1 -d $DbName -f (Join-Path $here 'verify-local-forum-db.sql')
