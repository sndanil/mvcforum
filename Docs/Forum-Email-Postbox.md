# Почта форума: переход с Яндекс.Почты на Yandex Cloud Postbox (01.12.2026)

## Причина

Яндекс 360 для бизнеса стал платным: без оплаты ящик переходит в режим «только чтение», SMTP-отправка перестаёт работать. В логе форума это выглядело так:

```
EXCEPTION sending mail to ...: Bad sequence of commands.
The server response was: 5.5.4 Error: send AUTH command first.
```

Дополнительно в настройках стоял порт 25 с `EnableSsl` — .NET `SmtpClient` умеет только STARTTLS (587), на 25-м порту Яндекс его не предлагает, поэтому AUTH не отправлялся.

## Что настроено

| Параметр | Значение |
|---|---|
| SMTP | `postbox.cloud.yandex.net` |
| Порт | `587` (STARTTLS) |
| Логин | ID API-ключа сервисного аккаунта `noreply` |
| Пароль | секрет API-ключа |
| SSL | да |
| From | `support@kayala-soft.ru` |

Настройки лежат в таблице `Settings` (как и раньше), на проде и на стенде.

## DNS

| Запись | Значение |
|---|---|
| DKIM (CNAME) | `egtbhne7krg7anpqmpc9-1._domainkey` → `egtbhne7krg7anpqmpc9-1.dkim.pstbx.ru` |
| DMARC | `v=DMARC1;p=none` |
| SPF | `v=spf1 include:spf.postbox.yandexcloud.net ~all` |

Проверка по заголовкам письма: `spf=pass`, `dkim=pass` (две подписи — Postbox и инфраструктуры), письмо попало во «Входящие».

**Замечание по SPF:** из записи убран `include:_spf.yandex.net`. Если письма будут отправляться и из веб-интерфейса Яндекс.Почты, нужно вернуть:

```
v=spf1 include:_spf.yandex.net include:spf.postbox.yandexcloud.net ~all
```

Старый ключ `mail._domainkey` (Яндекс) оставлен, он не мешает.

## Улучшения в письмах

| Что | Изменение |
|---|---|
| Имя отправителя | `From` теперь `«Каяла сообщество» <support@kayala-soft.ru>` (имя берётся из `Settings.ForumName`) |
| Разметка | убран двойной `<p>`: шаблон уже оборачивает имя получателя в `<p>`, код больше не добавляет второй |
| List-Unsubscribe | для писем-уведомлений (темы, категории, напоминания об отметке решения) добавляется заголовок `List-Unsubscribe: <mailto:support@kayala-soft.ru?subject=unsubscribe>` |

Письма о сбросе пароля и прочие транзакционные заголовок отписки не получают — это правильно по RFC 2369.

## Файлы

| Файл | Изменение |
|---|---|
| `MVCForum.Core/Models/Email.cs` | флаг `IsSubscription` |
| `MVCForum.Core/Services/NotificationService.cs` | письма по подписке помечаются флагом |
| `MVCForum.Core/Services/RecurringJobService.cs` | напоминание об отметке решения — тоже подписка |
| `MVCForum.Core/Services/EmailService.cs` | имя отправителя, `List-Unsubscribe`, исправление `<p>` |
| `MVCForum.Core/Services/LoggingService.cs` | логи в московском времени (`DateTime.Now` вместо `UtcNow`) |

## Проверка

- прямой SMTP-тест: `AUTH` проходит, письма от `noreply@` и `support@` принимаются (`250 OK: queued`);
- форум, «Забыли пароль» на проде: задача Hangfire `Succeeded`, ошибок отправки в логе нет;
- письмо в `support@kayala-soft.ru` пришло во «Входящие», `Authentication-Results: spf=pass ... dkim=pass`.

## Ограничения Postbox

- бесплатно до 2 000 писем в месяц, далее ~80 ₽ за 1 000;
- квота по умолчанию — 200 писем в сутки и 1 письмо/сек (увеличивается запросом в поддержку).
