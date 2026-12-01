tinymce.PluginManager.add("forumformat", function (editor) {
    // Спойлер: оборачивает выделение в <details class="spoiler">
    editor.addButton("forumspoiler", {
        text: "Спойлер",
        tooltip: "Скрыть выделенный текст или картинку под спойлер",
        onclick: function () {
            var content = editor.selection.getContent();
            if (!content) {
                content = "<p><br></p>";
            }

            editor.insertContent(
                '<details class="spoiler" open><summary>Спойлер</summary>' + content + "</details><p><br></p>"
            );
        }
    });

    // Inline-код: оборачивает выделение в <code>
    editor.addButton("forumcode", {
        text: "Код",
        tooltip: "Оформить выделенный текст как код",
        onclick: function () {
            var content = editor.selection.getContent() || "код";
            editor.insertContent("<code>" + content + "</code>");
        }
    });

    // Врезка-предупреждение: четыре типа
    function insertCallout(cssClass, title) {
        var content = editor.selection.getContent();
        if (!content) {
            content = "<p><br></p>";
        }

        editor.insertContent(
            '<aside class="callout ' + cssClass + '">' +
                '<p class="callout-title">' + title + "</p>" +
                content +
            "</aside><p><br></p>"
        );
    }

    editor.addButton("forumcallout", {
        type: "menubutton",
        text: "Внимание",
        tooltip: "Вставить блок-предупреждение",
        menu: [
            { text: "Внимание", onclick: function () { insertCallout("callout-warning", "Внимание"); } },
            { text: "Важно", onclick: function () { insertCallout("callout-danger", "Важно"); } },
            { text: "Информация", onclick: function () { insertCallout("callout-info", "Информация"); } },
            { text: "Совет", onclick: function () { insertCallout("callout-success", "Совет"); } }
        ]
    });
});
