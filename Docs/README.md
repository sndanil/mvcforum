# Документация форума (MVCForum на Linux)

Здесь лежит всё, что относится к форуму `community.kayala-soft.ru`: описание переноса,
доработок и вспомогательные скрипты.

## Документы

| Файл | О чём |
|---|---|
| `Community-Postgres-Migration.md` | Перенос форума с SQL Server на PostgreSQL и Linux |
| `Forum-Dark-Theme.md` | Тёмная тема, редактор, диалоги |
| `Forum-Post-Collapse.md` | Сворачивание длинных сообщений, флаг «всегда развёрнуто» |
| `Forum-Post-Highlights.md` | Выделение сообщений (решение / обновление / важно) |
| `Forum-Code-And-Spoilers.md` | Подсветка кода, блоки кода, спойлеры, тулбар редактора |
| `Forum-Callouts.md` | Блоки-врезки «Внимание / Важно / Информация / Совет» |
| `Forum-Post-Images.md` | Вставка картинок, лайтбокс |
| `Forum-Attachments.md` | Вложения к сообщениям |
| `Forum-Video.md` | Видео: загрузка (админ) и ссылки YouTube / Rutube / VK |
| `Forum-Short-Links.md` | Короткие ссылки: транслитерация slug'ов, 301, якоря `#pNNN` |
| `Forum-Topic-Delete.md` | Удаление темы: причина ошибки и исправление |
| `Forum-Admin-Case-Fix.md` | Исправление 500 в админке (регистр путей на Linux) |
| `Forum-Email-Postbox.md` | Почтовый провайдер (Postbox) |
| `refresh-test-stand.md` | Как обновить локальный стенд |

## Скрипты (`scripts/`)

Полный список с примерами — в [`scripts/README.md`](scripts/README.md).

| Скрипт | Назначение | Где запускать |
|---|---|---|
| `refresh-test-stand.ps1` | дамп с Linux → восстановление в локальный PostgreSQL | Windows |
| `create-test-user.ps1` | создать тестового пользователя напрямую в базе | Windows |
| `prepare-ui-test.ps1` | создать админа и залогиниться, выдать cookie | Windows |
| `cdp-screenshot.js` | скриншот страницы под залогиненным пользователем | Windows |
| `cdp-eval.js` | выполнить JS на странице и напечатать результат | Windows |
| `cdp-eval-file.js` | то же, выражение из файла + скриншот | Windows |
| `check-case-paths.py` | найти пути, не совпадающие по регистру | Linux |
| `tail-forum-log.py` | последние строки `LogFile.txt` | Linux |
| `check-forum-assets.sh` | найти битые `src`/`href` на странице | Linux |
| `test-forum-pages.sh` | smoke-тест основных страниц | Linux |
| `test-topic-delete.ps1` | регрессия удаления темы (нет «тем без сообщений») | Windows |
| `forum-dump-linux.sh` | сделать дамп базы форума | Linux |
| `mvcforum.service` | unit-файл systemd | Linux |
| `add-empty-topic-resource.sql` | идемпотентно добавить ресурс `Errors.EmptyTopicContent` | Linux |

## SQL (`sql/`)

| Файл | Назначение |
|---|---|
| `forum-pgtrgm-setup.sql` | установка триграммного расширения для поиска |
| `forum-search-indexes.sql` | индексы полнотекстового поиска |

## Что важно помнить

- Скрипты для Linux запускаются **на самом хосте** (порт `127.0.0.1:5001`) через `ssh danil@192.168.0.65`.
- Скрипты для Windows используют локальный стенд `http://127.0.0.1:5002`.
- Тестовые пользователи (`dsh-*`) создаются скриптами и должны удаляться после проверок — в базе должно оставаться 357 пользователей.
- Секретов в этой папке нет: SMTP-пароль и прочие ключи хранятся только в базе и на сервере.
- Разовые скрипты и временные выражения после задачи удаляются — в `scripts/` остаются только рабочие инструменты.
