DO $$
DECLARE
    ru uuid;
    en uuid;
    key_id uuid;
    rec record;
BEGIN
    SELECT "Id" INTO ru FROM "Language" WHERE "LanguageCulture" = 'ru-RU';
    SELECT "Id" INTO en FROM "Language" WHERE "LanguageCulture" = 'en-GB';

    IF ru IS NULL THEN
        RAISE EXCEPTION 'Russian language is not installed';
    END IF;

    CREATE TEMP TABLE locale_fix (
        key_name text,
        en_value text,
        ru_value text
    ) ON COMMIT DROP;

    INSERT INTO locale_fix (key_name, en_value, ru_value) VALUES
        ('Buttons.Continue', 'Continue', 'Продолжить'),
        ('Spam.FloodTestFailed', 'You are posting too quickly', 'Вы отправляете сообщения слишком быстро'),
        ('Post.MemberIsOnline', 'Online', 'в сети'),
        ('PM.MemberIsOnline', 'Online', 'в сети'),
        ('Members.LogonMicrosoftButton', 'Logon with Microsoft', 'Войти с учетной записью Microsoft'),
        ('Error.UnableToBanMember', 'Unable to ban this member', 'Не удалось заблокировать пользователя'),
        ('Error.UnableToUnBanMember', 'Unable to remove the ban from this member', 'Не удалось снять блокировку с пользователя'),
        ('Errors.Generic', 'Sorry, an error occurred', 'Извините, произошла ошибка'),
        ('Members.UnSuccessfulSrub', 'Unable to remove this member''s content', 'Не удалось очистить данные пользователя'),
        ('Post.IsTrustedUser', 'Trusted', 'Надежный');

    FOR rec IN SELECT * FROM locale_fix LOOP
        SELECT "Id" INTO key_id FROM "LocaleResourceKey" WHERE "Name" = rec.key_name;
        IF key_id IS NULL THEN
            key_id := gen_random_uuid();
            INSERT INTO "LocaleResourceKey" ("Id", "Name", "DateAdded")
            VALUES (key_id, rec.key_name, NOW() AT TIME ZONE 'utc');
        END IF;

        IF EXISTS (
            SELECT 1 FROM "LocaleStringResource"
            WHERE "LocaleResourceKey_Id" = key_id AND "Language_Id" = ru
        ) THEN
            UPDATE "LocaleStringResource"
            SET "ResourceValue" = rec.ru_value
            WHERE "LocaleResourceKey_Id" = key_id AND "Language_Id" = ru;
        ELSE
            INSERT INTO "LocaleStringResource" ("Id", "LocaleResourceKey_Id", "Language_Id", "ResourceValue")
            VALUES (gen_random_uuid(), key_id, ru, rec.ru_value);
        END IF;

        IF en IS NOT NULL AND NOT EXISTS (
            SELECT 1 FROM "LocaleStringResource"
            WHERE "LocaleResourceKey_Id" = key_id AND "Language_Id" = en
        ) THEN
            INSERT INTO "LocaleStringResource" ("Id", "LocaleResourceKey_Id", "Language_Id", "ResourceValue")
            VALUES (gen_random_uuid(), key_id, en, rec.en_value);
        END IF;
    END LOOP;
END $$;
