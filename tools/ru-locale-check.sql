SELECT k."Name", s."ResourceValue"
FROM "LocaleStringResource" s
JOIN "LocaleResourceKey" k ON k."Id" = s."LocaleResourceKey_Id"
JOIN "Language" l ON l."Id" = s."Language_Id"
WHERE l."LanguageCulture" = 'ru-RU'
  AND k."Name" IN (
    'Buttons.Continue',
    'Spam.FloodTestFailed',
    'Post.MemberIsOnline',
    'PM.MemberIsOnline',
    'Members.LogonMicrosoftButton',
    'Error.UnableToBanMember',
    'Error.UnableToUnBanMember',
    'Errors.Generic',
    'Members.UnSuccessfulSrub',
    'Post.IsTrustedUser'
  )
ORDER BY k."Name";
