# Админка: ошибка 500 после переноса на Linux (30.11.2026)

## Симптом

`https://community.kayala-soft.ru/admin/` отдавал страницу «Sorry, an error occurred.» (500).

## Причина

В журнале:

```
System.InvalidOperationException: The layout view
'~/Areas/Admin/Views/shared/_AdminLayout.cshtml' could not be located.
```

`Areas/Admin/Views/_ViewStart.cshtml` задавал макет в нижнем регистре: `Views/shared/…`, а каталог на Linux — `Shared`. На Windows IIS регистр не важен, поэтому ошибка проявилась только после переезда.

Второй, менее заметный случай: `_AdminScripts.cshtml` подключал `/Scripts/admin/admin.js`, а файл называется `Admin.js` — скрипт админки отдавал 404.

## Что исправлено

| Файл | Было | Стало |
|---|---|---|
| `Areas/Admin/Views/_ViewStart.cshtml` | `~/Areas/Admin/Views/shared/_AdminLayout.cshtml` | `~/Areas/Admin/Views/Shared/_AdminLayout.cshtml` |
| `Areas/Admin/Views/Shared/_AdminScripts.cshtml` | `~/Scripts/admin/admin.js` | `~/Scripts/admin/Admin.js` |

## Проверка

- на проде под временным администратором: `/admin/` → 200, `<title>MVC Forum Admin</title>`, блок `.mainadminbody` на месте, `Admin.js` подключён с версией;
- временный пользователь удалён, в базе снова 357 пользователей;
- необработанных исключений в журнале нет.

## Систематическая проверка регистра

Скрипт `Docs/scripts/check-case-paths.py` обходит все `.cshtml` в `Views` и `Areas`, вытаскивает пути вида `"~/…"` и проверяет их существование **с учётом регистра**:

- проверено 100 путей;
- реальных расхождений не осталось. Семь «ненайденных» — это `~/scripts/…` (нижний регистр), они работают, потому что в приложении замаплены оба префикса: `/Scripts` и `/scripts` на каталог `Scripts`.

## На будущее

Регистр в путях — главный источник таких поломок при переезде с Windows. При добавлении новых представлений и статики стоит сверяться с фактическими именами файлов; скрипт выше помогает это делать разом.
