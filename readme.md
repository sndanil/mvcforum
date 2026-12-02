# MVCForum — форк для community.kayala-soft.ru

Это **форк** [MVCForum](https://github.com/YodasMyDad/mvcforum) — форума на ASP.NET MVC, который развивался до 2018 года и сейчас автором не поддерживается. Ветка живёт своей жизнью: форум работает на [community.kayala-soft.ru](https://community.kayala-soft.ru), а за последний месяц полностью переехал с .NET Framework + SQL Server + IIS на **.NET 10 + PostgreSQL + Linux**.

Всё, что было в исходном форуме — разделы и категории, темы и сообщения, теги, опросы, личные сообщения, баллы и бейджи, права ролей, модерация, RSS, локализация, вложения — сохранено и работает. Пересказывать это в README смысла нет: ниже только то, что изменилось в форке.

> Фраза «There are no plans to convert to .NET Core» из README upstream больше не актуальна — конвертация сделана.

Коротко о главном за месяц: переезд на .NET 10 и PostgreSQL, развёртывание на Linux, русская локализация, новый поиск, тёмная тема и доработки редактора, читаемые ссылки, почта через Yandex Cloud Postbox. Подробности — ниже.

## Стек

| | |
|---|---|
| Платформа | .NET 10, ASP.NET Core MVC, EF Core 10 |
| База | PostgreSQL 18: `uuid`, `citext` (регистронезависимые строки как в SQL Server), `timestamp without time zone` |
| Провайдер | Npgsql, `Npgsql.EnableLegacyTimestampBehavior` |
| Фоновые задачи | Hangfire поверх PostgreSQL |
| Прод | Linux, Kestrel `127.0.0.1:5001` за Caddy, systemd, Postgres 18 |
| Локализация | ru-RU и en-GB |

Три проекта, все на `net10.0`:

| Проект | Что внутри |
|---|---|
| `MVCForum.Core` | домен, EF Core-контекст и миграции, сервисы, утилиты |
| `MvcForum.Plugins` | пайплайны создания/редактирования/удаления, бейджи |
| `MVCForum.Website` | `MvcForum.Web.csproj`: `Program.cs`, контроллеры, Razor, `Content` / `Scripts` / `Themes` |

Плюс `tools/ForumMigrator` — консольная утилита переноса данных MSSQL → PostgreSQL.

## Что сделано за последний месяц (20.11 — 02.12.2026)

27 коммитов, полная история — `git log 8ce33799..HEAD`.

### 1. Переезд на .NET 10 / ASP.NET Core (20–22.11)

- Все проекты переведены на SDK-style `net10.0`, ASP.NET Core MVC вместо ASP.NET MVC 5.
- `Global.asax`, `App_Start`, `RouteConfig`, `FilterConfig` и прочий хостинг IIS заменены на `Program.cs` и маршрутизацию ASP.NET Core.
- Unity заменён встроенным DI контейнером (остались совместимые шимы в `Application/MvcCompatibility.cs`).
- Forms-аутентификация → cookie-аутентификация + DataProtection, Web API → обычные контроллеры, `System.Web`-типы → шимы `Compatibility/SystemWebShims.cs`.
- `HttpPostedFileBase` → `IFormFile` (свой model binder), `ImageResizeMiddleware` вместо `ImageResizer`, HtmlSanitizer для постов.

### 2. PostgreSQL вместо SQL Server (29.11)

- Схема создаётся EF Core-миграциями: 35 доменных таблиц, все типы один-в-один (`uuid`, `citext`, `boolean`, `timestamp`).
- Миграции: `InitialPostgres`, `SearchTrigramIndexes`, `SearchFullTextIndexes`, `PostAlwaysExpanded`, `PostHighlight`, `SlugAliasesAndPostNumbers`.
- `tools/ForumMigrator` переносит строки из MSSQL: `session_replication_role = replica`, загрузка параметризованными `insert`, сверка `count(*)` по каждой таблице. Перенесено **21 727 строк, все 35 таблиц совпали**; Hangfire-таблицы остались в MSSQL как архив.
- Прод переключён 29.11: Caddy → Kestrel `127.0.0.1:5001`, база `mvcforum` в PostgreSQL 18.6, Hangfire создаёт свою схему `hangfire`.
- Локальный тестовый стенд с боевыми данными (PostgreSQL 18.4): восстановление дампа и обновление данных скриптом `Docs/scripts/refresh-test-stand.ps1`.

### 3. Развёртывание на Linux

- `systemd`-юнит `mvcforum.service`, публикация self-contained в `/opt/mvcforum`, строка подключения — в `/etc/mvcforum.env` (пересборка не затирает пароль в `appsettings.json`).
- Ключи DataProtection вынесены в `/var/lib/mvcforum/keys`, статика раздаётся из `Content`, `Scripts`, `Themes` (оба регистра префиксов — под старые ссылки), `UseForwardedHeaders` для Caddy.
- Исправлены все места, где на Windows регистр путей был не важен, а на Linux — важен: макет админки, `Admin.js`, favicon, логотип, ajax-loader, пути загрузок. Есть скрипт `check-case-paths.py` для поиска таких расхождений.

### 4. Русская локализация

- Полный `ru-RU.csv` в `Installer/`, русский интерфейс TinyMCE, локализация админки.
- `tools/ru-locale.sql` — идемпотентные правки строк локализации прямо в базе, `ru-locale-check.sql` — проверка.

### 5. Поиск (29–30.11)

- Исправлен регистр: `upper(...) LIKE` не работал на `citext` — заменено на `lower(...) LIKE`.
- Индексы `pg_trgm` (GIN) и полнотекстовый поиск с русской морфологией (`to_tsvector('russian')`).
- Гибридная схема: подстрока ИЛИ полнотекст — находятся и аббревиатуры («рмк»), и словоформы («тестирования»).
- AND вместо OR для многословных запросов, поиск по тегам и автору, подсветка совпадений через `<mark>`, подсказки «Возможно, вы имели в виду» при опечатках (`pg_trgm similarity`).

### 6. Тёмная тема (30.11)

- Три режима: «как в системе» (по умолчанию, следит за `prefers-color-scheme`), светлая, тёмная; выбор в `localStorage`.
- Без мигания: `data-theme` ставится inline-скриптом в `<head>` до CSS; поддержка `?theme=light|dark`.
- Перекрашены шапка, списки тем, таблицы, формы, пагинация, код и цитаты; отдельный CSS для TinyMCE и иконок тулбара.

### 7. Сообщения

- **Сворачивание длинных постов**: больше 300 px — свёрнуто с градиентом и кнопкой «Показать полностью»; якорь автоматически раскрывает нужный пост, состояние помнится в `localStorage`; флаг `Post.AlwaysExpanded` («Всегда» / «Обычно») для админов.
- **Выделение и решение**: решение темы — зелёная полоса, бейдж, ссылка «к решению»; новое поле `Post.Highlight` (0 — обычное, 1 — обновление, 2 — важно) с пунктом меню и блоком «Обновления в теме»; чип версии, найденной в тексте.
- **Код, спойлеры, таблицы**: Prism с подсветкой SQL/XML/C#/JS/JSON/Bash, нумерация строк, кнопка «Копировать», автосворачивание кода длиннее 30 строк; спойлер на нативном `<details>`; нормальные таблицы (плагин TinyMCE + санитайзер больше их не вырезает).
- **Врезки** «Внимание / Важно / Информация / Совет» — кнопка в тулбаре, разметка `aside.callout`.
- **Картинки**: свой лайтбокс — оригинал на весь экран, листание стрелками и клавишами, счётчик, Esc.
- **Вложения**: расширены разрешённые типы (архивы, офис, файлы конструктора — формы, скрипты, модули, локализация), имя файла видно сразу, подсказка с лимитами, лимит 5 МБ.
- **Видео**: кнопка «Видео» — ссылки YouTube / Rutube / VK Video (iframe строится на рендере по белому списку доменов) и загрузка файла админом до 100 МБ.
- **Тулбар редактора**: кнопки в одну строку, свои иконки под светлую и тёмную тему, русские подписи.

### 8. Короткие и читаемые ссылки (01–02.12)

- Транслитерация slug'ов: `тестовая-версия` → `testovaya-versiya` (492 существующие темы переведены, уникальность с суффиксами).
- Новая таблица `TopicSlugAlias` + **301** со старых адресов (и при переименовании темы).
- Порядковый номер сообщения `Post.Number` и короткий якорь `#p5664`; «Постоянная ссылка» больше не тянет `?order=all` и GUID, старые якоря `#comment-<guid>` сохранены.

### 9. Почта

- Переход с Яндекс.Почты на **Yandex Cloud Postbox**: `postbox.cloud.yandex.net`, порт 587 (STARTTLS), DKIM/SPF/DMARC настроены.
- В письмах: заголовок `List-Unsubscribe` для уведомлений по подпискам, имя форума в `From`, HTML-экранирование имени получателя.

### 10. Исправления

| Что | Причина / решение |
|---|---|
| 500 в админке | макет подключался в нижнем регистре (`Views/shared`) — на Linux не находился |
| 500 на `/category/` | `AsNoTracking()` + ленивая загрузка теневого ключа — убран |
| 500 на всех страницах под логином | ленивые загрузки в представлениях — `Include`/снятие `AsNoTracking` |
| 500 на `/home/following` и `/home/postedin` | подписки грузились без связанных сущностей |
| Удаление темы | FK `TopicSlugAlias` ломал удаление и оставлял темы без сообщений; алиасы удаляются, «битые» темы чистятся, ссылка отдаёт 302 на главную |
| Поиск | регистр и `AsNoTracking` — см. раздел 5 |
| Порядок тем | закреплённые темы снова идут первыми на главной |
| Вложения | исправлены пути, права и якорь после загрузки |

### 11. Документация и инструменты

- `Docs/` — план и итоги переноса, отдельный документ на каждую доработку (файлы, решения, проверки).
- `Docs/scripts/` — обновление тестового стенда, создание тестовых пользователей, CDP-скриншоты и проверки страниц, smoke-тесты, дамп с Linux.
- `Docs/sql/` — триграммы и индексы поиска.

## Быстрый старт

Нужны .NET 10 SDK и PostgreSQL 16+ (проверено на 18). Расширения `citext` и `pg_trgm` создают миграции, поэтому роль должна иметь на это права.

```powershell
# 1. база и роль
#    CREATE ROLE mvcforum LOGIN PASSWORD 'mvcforum';
#    CREATE DATABASE mvcforum OWNER mvcforum;

# 2. строка подключения (или в MVCForum.Website/appsettings.json)
$env:ConnectionStrings__MVCForumContext = "Host=localhost;Port=5432;Database=mvcforum;Username=mvcforum;Password=mvcforum"

# 3. запуск
dotnet run --project MVCForum.Website --urls http://127.0.0.1:5080
```

При старте приложение само применяет миграции (`Database.Migrate()`) и создаёт минимальные справочники (`ForumSeedService`). Первый запрос после старта долгий — Razor компилирует представления на лету.

## Публикация на Linux

```bash
dotnet publish MVCForum.Website -c Release -r linux-x64 --self-contained true -o publish-linux
```

Дальше — `Docs/scripts/mvcforum.service`, `EnvironmentFile=/etc/mvcforum.env` со строкой подключения и reverse proxy Caddy на `127.0.0.1:5001`. Учтите: на Linux регистр путей важен, каталог `Content/uploads` в git не попадает и переносится отдельно, а `Content/cache` пересоздаётся при запуске.

## Документация

| Где | О чём |
|---|---|
| [`Docs/README.md`](Docs/README.md) | индекс документов и скриптов |
| [`Docs/Community-Postgres-Migration.md`](Docs/Community-Postgres-Migration.md) | перенос на PostgreSQL и Linux: план, данные, проверки |
| [`Docs/Forum-Dark-Theme.md`](Docs/Forum-Dark-Theme.md) | тёмная тема и редактор |
| [`Docs/Forum-Post-Collapse.md`](Docs/Forum-Post-Collapse.md) | сворачивание сообщений |
| [`Docs/Forum-Post-Highlights.md`](Docs/Forum-Post-Highlights.md) | решение и выделенные сообщения |
| [`Docs/Forum-Code-And-Spoilers.md`](Docs/Forum-Code-And-Spoilers.md) | код, спойлеры, таблицы |
| [`Docs/Forum-Callouts.md`](Docs/Forum-Callouts.md) | врезки |
| [`Docs/Forum-Post-Images.md`](Docs/Forum-Post-Images.md) | лайтбокс картинок |
| [`Docs/Forum-Attachments.md`](Docs/Forum-Attachments.md) | вложения |
| [`Docs/Forum-Video.md`](Docs/Forum-Video.md) | видео |
| [`Docs/Forum-Short-Links.md`](Docs/Forum-Short-Links.md) | короткие ссылки и якоря |
| [`Docs/Forum-Email-Postbox.md`](Docs/Forum-Email-Postbox.md) | почта |
| [`Docs/Forum-Topic-Delete.md`](Docs/Forum-Topic-Delete.md) | удаление темы |
| [`Docs/Forum-Admin-Case-Fix.md`](Docs/Forum-Admin-Case-Fix.md) | регистр путей и админка |

## Репозиторий

- Форк: <https://github.com/sndanil/mvcforum>
- Upstream: <https://github.com/YodasMyDad/mvcforum>

## Лицензия

MIT — см. [LICENSE](LICENSE). © Lee Messenger.
