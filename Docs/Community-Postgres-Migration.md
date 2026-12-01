# Перенос community (MVCForum) на Linux + PostgreSQL

Состояние на 29.11.2026. Форум: `community.kayala-soft.ru`, сейчас IIS на Windows-ВМ (`192.168.0.138`), база `mvcforum` на том же MSSQL.

## 1. Исходное состояние

### Порт приложения (уже готов)

`D:\Projects\mvcforum` — три проекта, все на **net10.0**:

| Проект | Что |
|---|---|
| `MVCForum.Core` | домен, EF Core 10 + **Npgsql**, Hangfire, ImageSharp, HtmlSanitizer |
| `MvcForum.Plugins` | плагины форума |
| `MVCForum.Website` | `MvcForum.Web.csproj`, ASP.NET Core, cookie-auth, Hangfire server |

Что уже сделано в порте:

- `AddDbContext<MvcForumContext>().UseNpgsql(...)` — провайдер только PostgreSQL, MSSQL-кода нет;
- строка подключения: `Host=localhost;Port=5432;Database=mvcforum;Username=mvcforum;…`;
- `AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true)` — даты пишутся как `timestamp without time zone`, то есть как в MSSQL;
- миграция `Data/EfMigrations/20261117203612_InitialPostgres.cs` — создаёт схему и включает расширение **`citext`** (регистронезависимые строки, эмуляция SQL Server collation);
- при старте `Database.Migrate()` и `ForumSeedService.Seed()` — схема и минимальные справочники создаются сами;
- `Hangfire` переведён на `Hangfire.PostgreSql`;
- `UseForwardedHeaders` уже настроен (пригодится за Caddy);
- статика раздаётся из `Content`, `Scripts`, `Themes`, есть `ImageResizeMiddleware`.

Поиска на Lucene нет — поиск идёт SQL-запросами через `IPostService`, отдельного индекса переносить не нужно.

### Схема: совпадает с MSSQL полностью

Сравнил модель EF Core с живой базой `mvcforum`:

| | MSSQL | EF Core (PG) |
|---|---|---|
| Таблиц | 35 | 35 |
| Колонок | 283 | 283 |
| Расхождений по именам таблиц/колонок | — | **нет** |
| Identity-колонок в доменных таблицах | нет (ключи — `uniqueidentifier`) | нет (uuid) |

Типы отображаются один в один:

| MSSQL | PostgreSQL |
|---|---|
| `uniqueidentifier` (83) | `uuid` |
| `nvarchar` (96) | `citext` |
| `bit` (54) | `boolean` |
| `datetime` (25) | `timestamp without time zone` |
| `int` (24), `bigint` (1) | `integer`, `bigint` |

Это главный вывод: **схему генерировать не надо и колонки переименовывать не надо** — нужен только перенос строк.

### Данные

| Таблица | Строк |
|---|---|
| Post | 5 721 |
| MembershipUserPoints | 4 714 |
| Activity | 4 654 |
| PrivateMessage | 1 614 |
| UploadedFile | 838 |
| LocaleStringResource | 810 |
| Topic | 492 |
| BadgeTypeTimeLastChecked | 452 |
| LocaleResourceKey | 405 |
| Vote | 399 |
| TopicNotification | 365 |
| MembershipUsersInRoles | 357 |
| MembershipUser | 357 |
| MembershipUser_Badge | 166 |
| Topic_Tag | 161 |
| PostEdit | 80 |
| TopicTag | 33 |
| CategoryNotification | 30 |
| Favourite | 19 |
| CategoryPermissionForRole | 15 |
| Permission, Badge | 13, 12 |
| Category, Hash, __MigrationHistory | по 8 |
| MembershipRole | 3 |
| PollAnswer, Language | по 2 |
| PollVote, Poll, Schema, Server, Set, Settings, GlobalPermissionForRole, TagNotification | по 1 |
| Section, Counter, List, BannedEmail, BannedWord, Block | 0 |

Общий размер базы 208 МБ, но основное — таблицы Hangfire (`Job` 12 286, `JobQueue` 12 286, `JobParameter` 36 858, `State` 12 286). Домен весит единицы мегабайт, перенос быстрый.

**Таблицы Hangfire не переносим**: в PostgreSQL Hangfire создаёт свою схему, а старые задачи (в основном письма) остаются в MSSQL как архив. `__MigrationHistory` (EF6) тоже не нужен — у EF Core своя таблица.

### Файлы

- вложения — `~/Content/uploads/` (из `App_Data/forum.config`, ключ `UploadFolderPath`), в базе 838 записей `UploadedFile.Filename`;
- настройки форума — **не в базе**, а в `App_Data/forum.config` (12 КБ XML): языки, лимиты, путь загрузок;
- темы оформления — `Themes/`, плагины — `Plugins/` (сборка `MvcForum.Plugins`).

## 2. Целевая схема

```
Internet → Caddy (Linux) → community.kayala-soft.ru
                              ├─ статика (Content, Scripts, Themes)
                              └─ Kestrel 127.0.0.1:5001 (MVCForum, net10)
                                    ├─ PostgreSQL 17: база mvcforum (citext)
                                    └─ Hangfire → та же база, своя схема
```

Портал лицензий и форум — два независимых приложения на одном хосте (разные порты, разные базы).

## 3. План переноса

### Этап 0. Инвентарь и бэкап (30 мин)

- бэкап `mvcforum` (`BACKUP DATABASE mvcforum TO DISK=…`), снапшот ВМ;
- скопировать с ВМ папку сайта: `Content/uploads` (вложения), `App_Data/forum.config`, `Themes`, `Plugins`;
- зафиксировать версии: `dotnet --info` на хосте, версия PG.

### Этап 1. PostgreSQL на Linux-хосте (30 мин)

```bash
sudo apt install -y postgresql postgresql-contrib
sudo -u postgres psql -c "CREATE ROLE mvcforum LOGIN PASSWORD '…';"
sudo -u postgres psql -c "CREATE DATABASE mvcforum OWNER mvcforum;"
sudo -u postgres psql -d mvcforum -c "CREATE EXTENSION IF NOT EXISTS citext;"
sudo -u postgres psql -c "ALTER ROLE mvcforum SUPERUSER;"   # только на время миграции
```

Важно: `citext` создаётся до первого запуска приложения. Приложению на время миграции нужен `SUPERUSER` (для `session_replication_role` и отключения FK), после — вернуть обычные права.

Тюнинг под 30 ГБ RAM и маленькую базу — минимальный: `shared_buffers = 512MB`, `work_mem = 16MB`, `maintenance_work_mem = 256MB`.

Резервные копии: `pg_dump -Fc mvcforum > /backup/mvcforum-$(date +%F).dump`, ежедневно в cron.

### Этап 2. Запуск порта на пустой базе (30 мин)

- `dotnet publish MVCForum.Website -c Release -r linux-x64 --self-contained true`;
- выложить в `/opt/mvcforum`, `appsettings.json` с реальной строкой подключения;
- запустить один раз: `Database.Migrate()` создаст 35 таблиц + Hangfire-схему, `ForumSeedService` добавит только отсутствующее (язык, настройки);
- **важно**: сразу после этого очистить справочники, которые придут из MSSQL, чтобы не было конфликтов уникальных ключей при импорте (`Settings`, `Language`, `LocaleResourceKey`, `LocaleStringResource` — сид вставляет en-GB, в MSSQL два языка). Проще: временно отключить сид на время миграции (флаг в конфиге) либо удалить сид-строки перед импортом.

### Этап 3. Перенос данных (2–4 часа)

Отдельная консольная утилита `Tools/ForumMigrator` (net10, `Microsoft.Data.SqlClient` + `Npgsql`):

1. читает таблицы из MSSQL (`SELECT *` c явным списком колонок из общей схемы — она совпадает);
2. пишет в PG пакетами через `COPY … FROM STDIN (FORMAT BINARY)` или `NpgsqlBatch`;
3. порядок — по графу внешних ключей (51 FK), родители первыми; альтернатива — `SET session_replication_role = replica` и любой порядок, затем `ANALYZE`;
4. преобразования: `bool`, `Guid`, `DateTime` (как есть, Kind=Unspecified), `string` → `citext`;
5. после импорта — сверка: `count(*)` по каждой таблице против MSSQL, плюс контрольные суммы по ключевым колонкам (`min/max`, сумма id-хэшей).

Порядок таблиц (упрощённо): `Language`, `LocaleResourceKey` → `LocaleStringResource`; `MembershipRole`, `MembershipUser` → `MembershipUsersInRoles`, `MembershipUser_Badge`, `MembershipUserPoints`; `Section` → `Category` → `CategoryPermissionForRole`, `CategoryNotification`; `TopicTag` → `Topic_Tag`; `Topic` → `Post` → `PostEdit`, `UploadedFile`, `Vote`, `Favourite`; `Poll` → `PollAnswer`, `PollVote`; `Badge`, `Permission`, `Settings`, `BannedEmail`, `BannedWord`, `Block`, `Activity`, `TagNotification`, `TopicNotification`.

Отдельно проверить **citext-конфликты**: в SQL Server уникальность `UserName`/`Email` тоже регистронезависима, так что расхождений быть не должно, но перед импортом стоит прогнать:

```sql
SELECT lower(UserName), count(*) FROM MembershipUser GROUP BY lower(UserName) HAVING count(*) > 1;
SELECT lower(Email), count(*) FROM MembershipUser GROUP BY lower(Email) HAVING count(*) > 1;
```

### Этап 4. Файлы и настройки (20 мин)

- `Content/uploads` → `/opt/mvcforum/Content/uploads` (838 файлов, имена с кириллицей — копировать с сохранением UTF-8; проверить, что все `UploadedFile.Filename` на месте);
- `App_Data/forum.config` → `/opt/mvcforum/App_Data/forum.config`;
- `Themes`, `Plugins` — из сборки, плюс `MvcForum.Plugins.dll` в `bin`;
- права: каталог `Content/uploads` должен быть доступен на запись пользователю службы.

### Этап 5. Проверка (1–2 часа)

Тест-план на копии базы, до переключения:

- вход существующим пользователем (пароли в `MembershipUser.Password/PasswordSalt`, формат свой — не Identity, переносится как есть);
- главная, список тем, тема с постами и вложениями (картинки через `ImageResizeMiddleware`);
- создание темы, ответа, редактирование, цитата, упоминание, жалоба;
- личные сообщения, уведомления, подписки;
- поиск (SQL), теги, «репутация»/очки, значки;
- модерация, бан, права ролей (`CategoryPermissionForRole`, `GlobalPermissionForRole`);
- админка: настройки, языки/строки локализации, пользователи;
- Hangfire: панель открывается, `RecurringJob` создан, письма (если SMTP настроен);
- поведение ссылок: старые URL вида `/topic/…`, `/members/…` должны остаться прежними (маршруты те же), проверить 5–10 реальных ссылок из базы.

### Этап 6. Переключение (15–30 мин, окно ночью)

1. остановить IIS-сайт `community` на ВМ (только сайт, не пул), чтобы никто не писал в MSSQL;
2. прогнать утилиту переноса ещё раз (догон изменений — она умеет `truncate` + полный перенос, база маленькая);
3. запустить `mvcforum.service` на Linux;
4. в Caddy: `community.kayala-soft.ru → reverse_proxy 127.0.0.1:5001` (сейчас там `import win`);
5. `curl -I`, вход, создание теста, отправка ЛС;
6. откат: вернуть `import win` в Caddy + запустить сайт в IIS (база в MSSQL не менялась, кроме новых сообщений за время теста — их можно перенести повторно).

### Этап 7. Уборка (30 мин)

- бэкап MSSQL-базы `mvcforum` в архив, сайт IIS оставить остановленным;
- мониторинг: `journalctl -u mvcforum`, алерт на 502 от Caddy;
- `pg_dump` в cron, проверка восстановления;
- обновить `SUMMARY.md`.

## 4. Риски и что с ними делать

| Риск | Мера |
|---|---|
| `citext` требует прав суперпользователя | создать расширение заранее под `postgres`, роль приложения — обычная |
| Конфликт уникальных ключей при импорте (`Settings`, `Language`, локализация) | отключить сид на время миграции или чистить справочники перед импортом |
| Вложения с кириллицей в именах | копировать как есть, проверить выборкой «есть в БД, нет на диске» и наоборот |
| Куки и сессии после переключения | все пользователи разлогинятся (другой key ring) — предупредить заранее, это нормально |
| Время и часовые пояса | `EnableLegacyTimestampBehavior` уже включён, даты хранятся как в MSSQL; сервер — Europe/Moscow |
| Hangfire-история теряется | не критично: это очередь писем и служебные задачи, новая база создаст свою |
| Поиск на `citext` медленнее | на 5 тыс. постов несущественно; при росте — `pg_trgm` + GIN |
| `Database.Migrate()` при каждом старте | нормально для EF; следить, чтобы в проде не было незакоммиченных миграций |

## 5. Оценка

| Работа | Время |
|---|---|
| PostgreSQL, роль, права | 0,5 ч |
| Сборка и первый запуск на пустой базе | 0,5 ч |
| Утилита переноса + прогон + сверка | 3–5 ч |
| Файлы и настройки | 0,5 ч |
| Тест-план | 1–2 ч |
| Переключение и наблюдение | 0,5 ч |

Итого около одного рабочего дня, с запасом — полтора.

## 6. Что нужно от владельца

1. **Доступ к папке сайта на ВМ** (`C:\inetpub\...` или где лежит опубликованный форум) — нужно скопировать `Content/uploads` (838 файлов), `App_Data/forum.config`, `Themes`, `Plugins`. Через SMB-шару на ВМ было бы проще всего.
2. Подтвердить, что база `mvcforum` на `192.168.0.138` — та самая, что у живого форума (по данным совпадает: 5 721 пост, 357 пользователей, последняя активность 28–29 ноября).
3. Окно на переключение (достаточно 30 минут ночью).
4. SMTP-настройки, если письма должны уходить с нового хоста (сейчас они уходят с ВМ).

## 7. Что уже сделано (29.11.2026)

Этапы 0–5 выполнены, форум запущен на Linux и работает на перенесённых данных.

### Инфраструктура

- PostgreSQL **18.6** на хосте, роль `mvcforum`, база `mvcforum`, расширение `citext` создано заранее;
- строка подключения вынесена в `/etc/mvcforum.env` (`ConnectionStrings__MVCForumContext`), чтобы пересборка не затирала её в `appsettings.json` — на этом уже один раз споткнулись;
- служба `/etc/systemd/system/mvcforum.service`, `enabled`, слушает `127.0.0.1:5001`, работает от пользователя `mvcforum`.

### Схема

Создана самим приложением через EF Core migrations при первом запуске: 35 доменных таблиц + `__EFMigrationsHistory` + 12 таблиц Hangfire в схеме `hangfire`. Типы: `citext` 96 колонок, `uuid` 83, `boolean` 54, `timestamp` 25, `integer` 24.

### Данные

Утилита `D:\Projects\mvcforum\tools\ForumMigrator` (net10, `Microsoft.Data.SqlClient` + `Npgsql`):

- читает таблицы из MSSQL, пишет в PG параметризованными `insert` (по одной строке, для такого объёма быстро);
- перед загрузкой `truncate ... cascade` и `set session_replication_role = replica` (нужен superuser на время загрузки, потом снимается) — порядок таблиц не важен, циклы FK не мешают;
- преобразование типов по `data_type` из `information_schema`;
- после загрузки сверяет `count(*)` по каждой таблице.

Результат: **21 727 строк, все 35 таблиц совпали**. Hangfire-таблицы не переносились (в MSSQL остались как архив).

### Файлы

- `Content/uploads` — 136 МБ, 875 файлов; **все 838 имён из `UploadedFile` на месте**, 37 файлов-сирот тоже скопированы;
- `Themes` (Metro) и `App_Data/forum.config` — из шары `\\192.168.0.138\MvcForum`;
- живой `forum.config` отличается от порта только пустыми OAuth-ключами и регистром пути `~/content/uploads/` против `~/Content/uploads/` — **на Linux регистр важен**, поэтому оставлен конфиг порта.

### Найденные и исправленные проблемы

1. **`CategoryService.GetBySlugWithSubCategories`** — EF Core (в отличие от EF6) не умеет проецировать `IQueryable` в проекции: страница категории отдавала 500. Переписано на два запроса (категория, затем подкатегории).
2. **`X-Forwarded-Host` не был включён** — за Caddy абсолютные ссылки (`og:url`, редиректы) указывали бы на `127.0.0.1:5001`. Добавлено, проверено: с заголовками Caddy получается `https://community.kayala-soft.ru/...`.
3. **Пароль БД в `appsettings.json`** затирался при каждой публикации — вынесено в `EnvironmentFile`.

### Проверка

| Страница | Код |
|---|---|
| `/` (главная, 113 КБ) | 200 |
| `/thread/<slug>` (тема на 970 КБ, 36 вложений) | 200 |
| `/cat/<slug>` | 200 (было 500) |
| `/profile/<user>` | 200 |
| `/members/logon` | 200 |
| `/search?term=…` | 200, находит темы |
| вложение `/content/uploads/<guid>/<file>` | 200, `image/png` |

В логе приложения ошибок нет.

### Осталось

- переключить Caddy: `community.kayala-soft.ru → 127.0.0.1:5001`;
- остановить IIS-сайт `community` на ВМ;
- проверить вход реальным пользователем и создание темы (нужен пароль либо твой тест);
- проверить отправку почты (SMTP) с нового хоста;
- `pg_dump` в cron, обновить `SUMMARY.md`.
## 8. Кастомизации живого сайта, которых не было в порте (29.11.2026)

После переключения выяснилось, что на IIS-сайте было три доработки, которых в порте не оказалось. Старый сайт при этом ещё отвечал по HTTPS на ВМ (`--resolve community.kayala-soft.ru:443:192.168.0.138`), что позволило сравнить страницы один к одному.

### 1. Ссылки на основной сайт

В рабочей копии, из которой собирался деплой, лежал **исходный** `Views/Shared/_DocumentationBlock.cshtml` с ссылками на GitHub и mvcforum.com (в `HEAD` при этом уже был вариант с Каялой). На живом сайте он был переделан: блок «Дополнительные ссылки» с кнопками «Наш сайт» (kayala-soft.ru), «База знаний» (wiki), «Часто задаваемые вопросы» (wiki/4069) и счётчик Яндекс.Метрики.

Исправлено: живой файл положен и в репозиторий, и на хост. Проверка: на главной 4 ссылки на kayala-soft.ru и счётчик метрики.

### 2. Тема оформления

В порте была «родная» тема Metro из репозитория: другой логотип (3361 байт против 993), другой `Theme.css` (50676 против 48885), другой favicon. Из-за этого менялся цвет иконки восклицательного знака у важных тем — он наследуется от цвета ссылки в теме.

Исправлено: тема и `Content` скопированы с живого сайта. Сейчас `Theme.css` совпадает байт в байт (md5 `e06db5f4f12bb96fed1dfcca1bca5c93`).

### 3. Порядок важных тем на главной

`GetRecentTopics` в порте сортировал только по дате последнего поста. На живом сайте важные (закреплённые) темы шли первыми: `S S S . . .`. В коммите (`HEAD`) сортировка по `IsSticky` в `GetRecentTopics` есть, но в рабочей копии, из которой собирался деплой, её не было — то есть собирали не из того состояния, что в репозитории. Восстановил строку, рабочая копия снова совпадает с `HEAD`.

Исправлено в `TopicService.GetRecentTopics`:

```csharp
.OrderByDescending(x => x.IsSticky)
.ThenByDescending(x => x.LastPost.DateCreated);
```

Проверка: главная и категория «Новости и объявления» дают `S S S . . .`, список тем совпадает со старым сайтом поимённо.

### Что учитывать при следующих деплоях

Тема и `Content` живут вне репозитория — после публикации их надо накатывать снова:

```bash
sudo rsync -a --exclude uploads /mnt/mvcforum/Themes/ /opt/mvcforum/Themes/
sudo rsync -a --exclude uploads /mnt/mvcforum/Content/ /opt/mvcforum/Content/
sudo rm -rf /opt/mvcforum/Content/cache/*
sudo systemctl restart mvcforum
```

Отдельный скрипт синхронизации активов был нужен только на время миграции и после переезда удалён: активы теперь лежат в репозитории и на Linux. `_DocumentationBlock.cshtml` теперь в репозитории, его публикация не затрёт.

После обновления CSS пользователям нужен жёсткий refresh (Ctrl+F5) — файлы кэшируются браузером.
## 9. Ещё три расхождения, найденные при сверке (29.11.2026)

### 1. Favicon и логотип

В `_Layout.cshtml` пути были в нижнем регистре: `{theme.ThemePath}/content/images/favicon.ico` и `logo.png`. На Windows IIS регистр не важен, на Linux — важен, поэтому обе картинки отдавали 404, а в шапке вместо логотипа показывался alt-текст «MvcForum.RU» с иконкой битой картинки.

Исправлено в четырёх файлах: `_Layout.cshtml` (favicon, apple-touch-icon, logo), `Areas/Admin/Views/Shared/_AdminTopNav.cshtml` (логотип админки), `_JavaScript.cshtml` и `_SlideOutPanel.cshtml` (`~/content/Images/ajaxloader-large.gif`).

Проверка: `favicon.ico` и `logo.png` отдают 200 и снаружи, и локально.

### 2. «add tags» в поле тегов

Текст-заглушка живёт в минифицированном плагине `Scripts/jquery.tagsinput.min.js`. На живом сайте там было `defaultText:"добавить метку"`, в порте — `defaultText:"add a tag"`. Заменён файл с живого сайта (6592 байта вместо 6574).

### 3. `/category/` — 500

Страница «Все категории» падала: `InvalidOperationException: The navigation 'Topic.User' cannot be loaded because one or more of the key or foreign key properties are shadow properties and the entity is not being tracked`.

Причина: `CategoryService.GetAllMainCategoriesInSummary` и `GetAllMainCategoriesInSummaryGroupedBySection` грузили категории через `AsNoTracking()`, а в `_Category.cshtml` дергается `LatestTopic.User` — ленивая загрузка у неотслеживаемой сущности с теневым ключом невозможна. Убрал `AsNoTracking()` в обоих методах (8 категорий, производительность не страдает).

Проверка: `/category/` отдаёт 200 и 7 ссылок на категории — столько же, сколько на старом сайте.

### 4. Ключи DataProtection вынесены из каталога приложения

Ключи лежали в `/opt/mvcforum/.aspnet/DataProtection-Keys`, то есть внутри каталога публикации. Каждый деплой заменяет каталог → новый key ring → все пользователи разлогиниваются, а старые antiforgery-токены дают `CryptographicException: The key ... was not found in the key ring`.

Исправлено в `Program.cs`:

```csharp
builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(
        builder.Configuration["DataProtection:KeysPath"] ?? "/var/lib/mvcforum/keys"));
```

Существующие ключи скопированы в `/var/lib/mvcforum/keys`, владелец — `mvcforum`.

### Проверка ассетов

Скрипт `Docs/scripts/check-forum-assets.sh` обходит все `src`/`href` на странице (с раскрытием HTML-сущностей) и проверяет коды:

```
/              URL: 145, не 200: 0
/category/     URL:  80, не 200: 0
/members/logon URL:  47, не 200: 0
```
## 10. Подписки и права пользователя (29.11.2026)

### `/home/following` и `/home/postedin` — 500

На старом сайте обе страницы для анонима отдают `302 → /members/logon?ReturnUrl=…`. В порте у `HomeController.Following` и `PostedIn` не было `[Authorize]`, страница рендерилась анонимно, а дочерние экшены (`GetSubscribedCategories`, `GetSubscribedTopics`, `TopicsMemberHasPostedIn`) получали `loggedOnReadOnlyUser == null` и падали с `NullReferenceException`.

Отдельная тонкость: `[ChildActionOnly]` и `[Authorize]` на дочерних экшенах не срабатывают, потому что `Html.Action` в порте реализован вручную (`AspNetCoreHtmlExtensions.InvokeChild`) и не прогоняет фильтры авторизации.

Исправлено:

- `[Authorize]` на `Following` и `PostedIn` — аноним получает тот же `302`, что и на старом сайте;
- дочерние экшены загружают пользователя с `removeTracking: false` — иначе ленивая загрузка `CategoryNotifications`/`TopicNotifications` невозможна (по умолчанию `GetMembershipUser` отдаёт отсоединённую сущность);
- добавлены проверки на `null` с пустой моделью.

### Все страницы под логином отдавали 500

Более серьёзная находка: `GlobalPermissionForRoleService.GetAll(role)` и `GetAll()` делали

```csharp
_context.GlobalPermissionForRole.AsNoTracking().Include(x => x.MembershipRole)…
    .ToDictionary(catRow => catRow.Permission)
```

без `Include(x => x.Permission)`. Обращение к `Permission` у отсоединённой сущности → `InvalidOperationException: The navigation 'GlobalPermissionForRole.Permission' cannot be loaded…`. Этот код вызывается при расчёте прав в шапке, то есть падала **любая** страница для вошедшего пользователя.

Добавлен `Include(x => x.Permission)` в оба метода.

### Проверка под живым пользователем

Чтобы не гадать, зарегистрировал временного пользователя через форму регистрации (контрольный вопрос «сколько будет два плюс три» — ответ `5`), вошёл и проверил:

| Страница | Под логином | Анонимно |
|---|---|---|
| `/` | 200 (116 КБ) | 200 |
| `/home/activity` | 200 (60 КБ) | 200 |
| `/home/following` | 200 (26 КБ) | 302 → логин |
| `/home/postedin` | 200 (25 КБ) | 302 → логин |

После проверки пользователь `dsh-test` удалён (вместе со строками в `MembershipUsersInRoles`), в базе снова 357 пользователей, как было.
## 11. Поиск (29.11.2026)

### Почему ничего не находилось

`PostService.SearchPosts` строил условие так:

```csharp
postFilter = postFilter.Or(x => x.PostContent.ToUpper().Contains(sTerm) || …);
```

а `StringUtils.ReturnSearchString` до этого приводит запрос к **нижнему** регистру (`searchTerm.ToLower()`). На SQL Server с регистронезависимой collation `upper(content) LIKE '%рмк%'` работал, в PostgreSQL — нет.

Проверка на живой базе:

```
upper("PostContent"::text) like '%рмк%'  ->    0
"PostContent" like '%рмк%' (citext)      ->  650
```

### Что исправлено

```csharp
var pattern = $"%{sTerm}%";
postFilter = postFilter.Or(x =>
    EF.Functions.Like(x.PostContent.ToLower(), pattern) ||
    (x.IsTopicStarter && EF.Functions.Like(x.Topic.Name.ToLower(), pattern)));
```

`lower(...) LIKE` даёт регистронезависимое сравнение и совпадает с индексом.

Попутно: в `SearchPosts` убран `AsNoTracking()` — иначе страница результатов падала, потому что `_PostSearch.cshtml` обращается к `ParentTopic.User`, `ParentTopic.Tags` и `Post.Files`, которые подгружаются лениво.

### Результаты

| Запрос | Новый сайт | Старый сайт |
|---|---|---|
| `рмк` | 656 результатов, 200 | 25 ссылок на странице, 200 |
| `упд` | 10 результатов | совпадает с выдачей |
| `тест` | 319 результатов | — |

Время ответа страницы поиска — около 0,24 с.

### Индексы

Добавлена EF-миграция `20261129200346_SearchTrigramIndexes`:

```sql
CREATE EXTENSION IF NOT EXISTS pg_trgm;
CREATE INDEX ix_post_content_trgm ON "Post"  USING gin ((lower(("PostContent")::text)) gin_trgm_ops);
CREATE INDEX ix_topic_name_trgm   ON "Topic" USING gin ((lower(("Name")::text)) gin_trgm_ops);
```

Индексы по `citext`-колонке напрямую планировщик не берёт — поэтому именно `lower(...)`.

Честное замечание: на текущих 5,7 тыс. постов PostgreSQL предпочитает последовательное сканирование (60–80 мс на запрос) — индексы созданы на вырост и подхватятся при росте таблицы. Сами индексы занимают 11 МБ (`Post`) и 160 КБ (`Topic`).

### Чем ещё можно улучшить

1. **Полнотекстовый поиск** — `to_tsvector('russian', …)` + GIN + `plainto_tsquery('russian', …)`: русская морфология («РМКа» найдётся по «рмк»), ранжирование по релевантности, скорость. Требует миграции и меняет семантику (перестанут находиться обрывки слов), поэтому делать отдельным шагом.
2. **AND вместо OR** для нескольких слов: сейчас находится любое слово, обычно ждут все.
3. **Поиск по тегам** (`TopicTag`) и по автору сообщения.
4. **Подсветка совпадений** в результатах.
5. **`pg_trgm` similarity** для опечаток (`%`-оператор `similarity(term, content) > 0.3`).
## 12. Поиск: доработки по плану (29.11.2026)

Все пять пунктов из раздела «Чем ещё можно улучшить» реализованы.

### 1. Полнотекстовый поиск с русской морфологией

Схема поиска стала гибридной:

```
(подстрока: все слова встречаются в тексте)  ИЛИ  (полнотекст: to_tsvector('russian') @@ plainto_tsquery)
```

Подстрока даёт полноту для аббревиатур и обрывков («рмк»), полнотекст — словоформы, которые по подстроке не находятся («тестирования» → «тест»). Чистый FTS без подстроки терял бы результаты: на «тест» он даёт 33 совпадения против 318 у подстроки, потому что стеммер приводит «тестовая» к «тестов».

Миграция `20261129202244_SearchFullTextIndexes`:

```sql
CREATE INDEX ix_post_fts  ON "Post"  USING gin (to_tsvector('russian', ("PostContent")::text));
CREATE INDEX ix_topic_fts ON "Topic" USING gin (to_tsvector('russian', ("Name")::text));
```

### 2. AND вместо OR

Многословный запрос теперь требует присутствия всех слов: «рмк счет» — 106 результатов (раньше OR дал бы сотни). В полнотекстовой ветке это обеспечивает сам `plainto_tsquery`, в подстрочной — `PredicateBuilder.And`.

### 3. Поиск по тегам и автору

Добавлена третья ветка: совпадение в `TopicTag.Tag` (у темы, а не у всех её постов) или в `MembershipUser.UserName`.

### 4. Подсветка совпадений

`Application/Helpers/HighlightHelper.cs` режет HTML на теги и текстовые узлы и подставляет `<mark>` только в текст — разметка не ломается. Подсвечиваются тело сообщения и название темы, стиль `mark` добавлен в представление.

### 5. Подсказки при опечатках

Если результатов 0, запрос через `pg_trgm` ищет похожие названия тем и теги:

```sql
select "Value" from (
  select distinct "Name"::text as "Value", similarity("Name"::text, {0}) as score from "Topic"
  union all
  select distinct "Tag"::text  as "Value", similarity("Tag"::text,  {0}) as score from "TopicTag"
) s where s.score > 0.25 order by s.score desc limit 5
```

На странице выводится «Возможно, вы имели в виду: …» со ссылками на поиск.

### Проверка

| Запрос | Результатов | Подсветка |
|---|---|---|
| `рмк` | 663 | 45 фрагментов |
| `упд` | 10 | 15 |
| `тест` | 319 | 38 |
| `тестирования` | 13 (до FTS — 0) | 10 |
| `рмк счет` (AND) | 106 | 51 |
| `меркурий` (тег) | 74 | 11 |
| `berivan` (автор) | 376 | — |
| `рмкк` (опечатка) | 0 + подсказки «рмк», «Вид РМК» | — |

Ошибок в журнале нет, страницы форума — 200.

### Что осталось из идей

Подсказки для опечаток ищутся только по названиям тем и тегам: для слова из тела сообщения (например, «тестировние») подсказки не будет. Если понадобится — можно построить словарь частых слов из `PostContent` или использовать `ts_lexize`.
## 13. Локальный тестовый стенд (30.11.2026)

Боевые данные перенесены в локальный PostgreSQL 18.4 на этой машине.

### Что получилось

| | Значение |
|---|---|
| Сервер | PostgreSQL 18.4, `127.0.0.1:5432` |
| База | `mvcforum` (владелец — роль `mvcforum`) |
| Роль | `mvcforum` / `mvcforum` |
| Размер | 43 МБ |
| Схема | 36 таблиц `public` + 12 таблиц `hangfire` |
| Расширения | `citext` 1.8, `pg_trgm` 1.6 |
| Миграции | все три (Initial, SearchTrigram, SearchFullText) |
| Данные | Post 5721, Topic 492, MembershipUser 357, PrivateMessage 1614, UploadedFile 838, Activity 4655 |
| Вложения | `MVCForum.Website\Content\uploads` — 883 файла, 134 МБ |

### Как переносили

```bash
# на Linux-хосте
sudo -u postgres pg_dump -Fc -d mvcforum -f /tmp/mvcforum_linux.dump
```

```powershell
# локально
scp danil@192.168.0.65:/tmp/mvcforum_linux.dump .
& "C:\Program Files\PostgreSQL\18\bin\pg_restore.exe" -U mvcforum -h 127.0.0.1 -d mvcforum `
    --clean --if-exists --no-owner --no-acl mvcforum_linux.dump
```

Ключи `--clean --if-exists` нужны, потому что локальная база уже существовала: объекты удаляются и создаются заново. `--no-owner --no-acl` — потому что роль `mvcforum` в локальном кластере не суперпользователь.

Вложения скачаны архивом с хоста и распакованы в `MVCForum.Website\Content\uploads` (каталог в `.gitignore`, в репозиторий не попадёт).

### Запуск стенда

Строка подключения в `MVCForum.Website\appsettings.json` уже указывает на локальную базу (`Host=localhost;Port=5432;Database=mvcforum;Username=mvcforum;Password=mvcforum`), поэтому достаточно:

```powershell
dotnet run --project D:\Projects\mvcforum\MVCForum.Website\MvcForum.Web.csproj -c Release
```

Первый запрос после старта идёт 30+ секунд — Razor компилирует представления на лету (`AddRazorRuntimeCompilation`), дальше страницы отдаются за 0,2 с.

Проверено на стенде: главная (65 ссылок на темы), страница темы (946 КБ с вложениями), `/category/`, `/members/logon`, поиск с подсветкой — всё 200, картинки из вложений отдаются.

### Обновление данных

`Docs/scripts/refresh-test-stand.ps1` — полный цикл: дамп на хосте → scp → бэкап локальной базы → восстановление → проверка. Инструкция: `Docs/refresh-test-stand.md`.

Файлы рядом со скриптом:

- `mvcforum_linux.dump` — последний дамп с хоста;
- `mvcforum_local_backup.dump` — состояние локальной базы до восстановления (0,2 МБ, почти пустая).