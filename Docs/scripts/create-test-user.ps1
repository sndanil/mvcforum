# Создаёт тестового пользователя напрямую в базе — без регистрации через сайт,
# чтобы форум не рассылал письма о новой регистрации.
# Использование: powershell -File create-test-user.ps1 -UserName dsh-test -Password pass -Role Admin
param(
    [string]$UserName = 'dsh-test',
    [string]$Password = 'dsh-test-pass-123',
    [string]$Role = 'Admin',
    [string]$Database = 'mvcforum',
    [string]$DbHost = '127.0.0.1'
)

$ErrorActionPreference = 'Stop'
$psql = 'C:\Program Files\PostgreSQL\18\bin\psql.exe'
$env:PGPASSWORD = 'mvcforum'

# Соль и хэш по схеме форума: Base64(SHA256(password + salt))
$saltBytes = New-Object byte[] 32
$rng = [Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($saltBytes)
$salt = [Convert]::ToBase64String($saltBytes)

$sha = [Security.Cryptography.SHA256]::Create()
$hashBytes = $sha.ComputeHash([Text.Encoding]::UTF8.GetBytes($Password + $salt))
$hash = [Convert]::ToBase64String($hashBytes)

$id = [guid]::NewGuid().ToString()
$slug = $UserName.ToLowerInvariant()

$sqlFile = Join-Path $env:TEMP "create-test-user-$id.sql"
$sql = @"
begin;

delete from "MembershipUsersInRoles"
where "UserIdentifier" in (select "Id" from "MembershipUser" where "UserName" = '$UserName');
delete from "MembershipUserPoints"
where "MembershipUser_Id" in (select "Id" from "MembershipUser" where "UserName" = '$UserName');
delete from "MembershipUser" where "UserName" = '$UserName';

insert into "MembershipUser" (
    "Id", "UserName", "Password", "PasswordSalt", "Email", "Slug",
    "IsApproved", "IsLockedOut", "IsBanned", "IsTrustedUser",
    "CreateDate", "LastLoginDate", "LastPasswordChangedDate", "LastLockoutDate",
    "FailedPasswordAttemptCount", "FailedPasswordAnswerAttempt"
) values (
    '$id', '$UserName', '$hash', '$salt', '$UserName@local', '$slug',
    true, false, false, false,
    now(), now(), now(), now(),
    0, 0
);

insert into "MembershipUsersInRoles" ("UserIdentifier", "RoleIdentifier")
select '$id', "Id" from "MembershipRole" where "RoleName" = '$Role';

commit;
"@

[IO.File]::WriteAllText($sqlFile, $sql, (New-Object System.Text.UTF8Encoding($false)))
& $psql -U mvcforum -h $DbHost -d $Database -v ON_ERROR_STOP=1 -f $sqlFile | Out-Null

Write-Host "создан пользователь $UserName (id $id, роль $Role), письма не отправлялись"
