# Видео в сообщениях (02.12.2026)

## Что сделано

В редакторе появилась кнопка **«Видео»** (иконка камеры) рядом с картинкой. Диалог:

- **Ссылка** — YouTube, Rutube, VK Video или прямой файл `.mp4 / .webm / .ogg`;
- **Загрузить файл** — только администратор: mp4/webm/ogg, до **100 МБ**.

Что вставляется:

| Ввод | Разметка |
|---|---|
| прямой файл (`…/movie.mp4`) | `<video class="postvideo" controls preload="metadata" src="…">` |
| загруженный файл | то же, файл сохраняется в `Content/uploads/<id пользователя>/` |
| YouTube / Rutube / VK | в пост попадает ссылка, а **iframe строится на рендере** по белому списку доменов |

## Почему ссылка, а не iframe в посте

Хранить готовый `<iframe>` в сообщении небезопасно (XSS через `javascript:`/чужие домены) и санитайзер его вырежет. Поэтому в базе остаётся ссылка, а `StringUtils.EmbedVideosInPosts` на рендере подставляет плеер только для известных доменов.

## Поддержка платформ

| Платформа | Формат ссылки | Embed |
|---|---|---|
| YouTube | `youtube.com/watch?v=…`, `youtu.be/…` | `youtube.com/embed/<id>` |
| Rutube | `rutube.ru/video/<32 hex>/`, `rutube.ru/shorts/<id>/` | `rutube.ru/play/embed/<id>` |
| VK Video | `vk.com/video-123456_789`, `vkvideo.ru/video-123456_789` | `vk.com/video_ext.php?oid=…&id=…` (hash сохраняется) |
| Прямой файл | `….mp4 / .webm / .ogg` | `<video>` |

## Файлы

| Файл | Что |
|---|---|
| `Controllers/ApiControllers/TinyMcePluginsController.cs` | `POST /api/TinyMce/UploadVideo` — только роль Admin, типы mp4/webm/ogg, ≤ 100 МБ |
| `MVCForum.Core/Utilities/StringUtils.cs` | эмбеды Rutube и VK в `EmbedVideosInPosts` |
| `MVCForum.Core/Compatibility/SystemWebShims.cs` | санитайзер: теги `video`, `source`, атрибуты `controls`, `preload`, `poster`, `playsinline`, `width`, `height`; класс `postvideo` |
| `Content/tinymceplugins/videoinsert.js` | кнопка и диалог, загрузка через fetch |
| `Content/post-video.css` | адаптивное видео: `width:100%`, `height:auto`, `max-height:520px` |
| `Views/Shared/customeditors/tinymceeditor.cshtml` | кнопка в тулбаре, `extended_valid_elements` для `video`/`source`, флаги `forumCanUploadVideo`, `forumVideoUploadUrl` |
| `Views/Shared/_StyleSheets.cshtml` | подключение `post-video.css` |

## Проверка

- загрузка под админом: вернула путь `/content/uploads/…/test-video.mp4`;
- загрузка под обычным пользователем: пустой ответ (файл не сохранён);
- диалог: заголовок «Вставить видео», поле ссылки, файловое поле (у админа); вставка прямой ссылки дала `<video class="postvideo" …>`;
- сообщение с `<video>` и ссылками Rutube/VK/YouTube: на странице 1 `<video>` и 3 iframe (rutube/vk/youtube), исходные ссылки заменены плеерами;
- видео занимает ширину поста (698 px) и ограничено по высоте.

## Ограничения

- ffmpeg на сервере нет, поэтому постер-кадр не генерируется — браузер подгружает первый кадр сам (`preload="metadata"`);
- размер одного файла — 100 МБ (проверяется на клиенте и на сервере);
- загрузка доступна только администраторам, обычные пользователи могут вставлять видео ссылкой.
