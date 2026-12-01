tinymce.PluginManager.add("forumvideo", function (editor) {
    var canUpload = window.forumCanUploadVideo === true;
    var uploadUrl = window.forumVideoUploadUrl || "/api/TinyMce/UploadVideo";

        function warn(message) {
        editor.windowManager.alert(message);
    }

    function insertVideo(markup) {
        editor.insertContent(markup + "<p><br></p>");
    }

    function videoTag(url) {
        return '<video class="postvideo" controls preload="metadata" src="' + url + '"></video>';
    }

    function isDirectVideo(url) {
        return /\.(mp4|webm|ogg)(\?|#|$)/i.test(url);
    }

    function isEmbeddable(url) {
        return /(youtube\.com|youtu\.be|rutube\.ru|vk\.com\/video|vkvideo\.ru)/i.test(url);
    }

    function openDialog() {
        var body = [
            {
                type: "textbox",
                name: "url",
                label: "Ссылка на видео",
                placeholder: "YouTube, Rutube, VK или прямой файл .mp4"
            }
        ];

        if (canUpload) {
            body.push({
                type: "container",
                html: '<div class="forumvideofile"><label>Или загрузить файл (до 100 МБ, mp4 / webm / ogg)</label>' +
                    '<input type="file" id="forumVideoFile" accept="video/mp4,video/webm,video/ogg"></div>'
            });
        }

        editor.windowManager.open({
            title: "Вставить видео",
            width: 540,
            height: canUpload ? 250 : 170,
            body: body,
            onSubmit: function (event) {
                var dialog = this;
                var url = (event.data.url || "").trim();
                var fileInput = document.getElementById("forumVideoFile");

                if (fileInput && fileInput.files && fileInput.files.length > 0) {
                    var file = fileInput.files[0];
                    if (file.size > 100 * 1024 * 1024) {
                        warn("Файл больше 100 МБ (максимум 100 МБ)");
                        return false;
                    }

                    var data = new FormData();
                    data.append("file", file);

                    fetch(uploadUrl, { method: "POST", body: data, credentials: "same-origin" })
                        .then(function (response) { return response.text(); })
                        .then(function (path) {
                            if (!path) {
                                warn("Не удалось загрузить видео");
                                return;
                            }
                            insertVideo(videoTag(path));
                            dialog.close();
                        })
                        .catch(function () {
                            warn("Не удалось загрузить видео");
                        });
                    return;
                }

                if (!url) {
                    warn("Укажите ссылку или выберите файл");
                    return;
                }

                if (isDirectVideo(url)) {
                    insertVideo(videoTag(url));
                    dialog.close();
                    return;
                }

                if (isEmbeddable(url)) {
                    insertVideo("<p>" + url + "</p>");
                    dialog.close();
                    return;
                }

                warn("Поддерживаются YouTube, Rutube, VK и прямые ссылки .mp4 / .webm / .ogg");
            }
        });
    }

    editor.addButton("forumvideo", {
        icon: "media",
        tooltip: "Видео: загрузить файл или вставить ссылку",
        onclick: openDialog
    });
});
