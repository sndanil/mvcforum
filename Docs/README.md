# Документация форума (MVCForum на Linux)

Здесь лежит всё, что относится к форуму `community.kayala-soft.ru`: описание переноса,
доработок и вспомогательные скрипты.

## Документы

| Файл | О чём |
|---|---|
| `Community-Postgres-Migration.md` | перенос форума с Windows/IIS + SQL Server на Linux + PostgreSQL |
| `Forum-Admin-Case-Fix.md` | регистр путей в админке (ошибка 500 после переезда) |
| `Forum-Attachments.md` | вложения в сообщениях: расширения, имя файла, подсказка, якорь |
| `Forum-Callouts.md` | блоки-выноски в редакторе |
| `Forum-Code-And-Spoilers.md` | вставка кода и спойлеры |
| `Forum-Dark-Theme.md` | тёмная тема: переключатель, редактор, диалоги |
| `Forum-Email-Postbox.md` | почта: переход с Яндекс.Почты на Yandex Cloud Postbox |
| `Forum-Post-Collapse.md` | сворачивание длинных сообщений |
| `Forum-Post-Highlights.md` | подсветка решения и выделенные сообщения |
| `Forum-Post-Images.md` | картинки в сообщениях |
| `Forum-Short-Links.md` | короткие ссылки на последнее сообщение темы |
| `refresh-test-stand.md` | как обновить локальный тестовый стенд данными с прода |

## Скрипты (`scripts/`)

| Скрипт | Назначение | Где запускать |
|---|---|---|
| `refresh-test-stand.ps1` | дамп с Linux → восстановление в локальный PostgreSQL | Windows |
| `login-editor-test.ps1` | регистрирует временного админа и печатает cookie для CDP | Windows |
| `cdp-screenshot.js` | скриншот страницы под залогиненным пользователем | Windows |
| `cdp-dialog-screenshot.js` | скриншот с выполнением JS перед снимком | Windows |
| `cdp-eval.js` | выполнить JS на странице и напечатать результат | Windows |
| `cdp-hover-check.js` | проверить цвет элемента при наведении | Windows |
| `check-case-paths.py` | найти пути `~/…` в представлениях, не совпадающие по регистру | Linux |
| `tail-forum-log.py` | последние строки `LogFile.txt` | Linux |
| `read-forum-upload-config.py` | показать настройки загрузки файлов | Linux |
| `update-forum-upload-extensions.py` | обновить список разрешённых расширений | Linux |
| `check-forum-assets.sh` | пройти по странице и найти битые `src`/`href` | Linux |
| `check-forum-search.sh` | быстрый тест поиска | Linux |
| `check-post-collapse.sh` | проверка сворачивания сообщений | Linux |
| `test-forum-pages.sh` | smoke-тест основных страниц | Linux |
| `forum-dump-linux.sh` | сделать дамп базы форума | Linux |
| `mvcforum.service` | unit-файл systemd | Linux |

## SQL (`sql/`)

| Файл | Назначение |
|---|---|
| `forum-pgtrgm-setup.sql` | расширения `pg_trgm`, `citext` |
| `forum-search-indexes.sql` | индексы полнотекстового поиска |

## Что важно помнить

- Скрипты для Linux запускаются **на самом хосте** (порт `127.0.0.1:5001`) через `ssh danil@192.168.0.65`.
- Скрипты для Windows используют локальный стенд `http://127.0.0.1:5002`.
- Тестовые пользователи (`dsh-*`) создаются скриптами и должны удаляться после проверок — в базе должно оставаться 357 пользователей.
- Секретов в этой папке нет: SMTP-пароль и прочие ключи хранятся только в базе и на сервере.
