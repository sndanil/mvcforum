(function () {
    'use strict';

    // Сколько строк кода показывать до сворачивания под спойлер
    var MAX_VISIBLE_LINES = 30;

    function getCodeBlocks() {
        return document.querySelectorAll('.postcontent pre[class*="language-"]');
    }

    function countLines(pre) {
        var text = pre.textContent || '';
        return text.replace(/\s+$/, '').split('\n').length;
    }

    // Длинный код сворачиваем в <details>, чтобы не растягивать сообщение
    function collapseLongCode() {
        Array.prototype.forEach.call(getCodeBlocks(), function (pre) {
            if (pre.closest('details.code-fold')) {
                return;
            }

            var lines = countLines(pre);
            if (lines <= MAX_VISIBLE_LINES) {
                return;
            }

            var details = document.createElement('details');
            details.className = 'spoiler code-fold';

            var summary = document.createElement('summary');
            summary.textContent = 'Показать код (' + lines + ' строк)';
            details.appendChild(summary);

            pre.parentNode.insertBefore(details, pre);
            details.appendChild(pre);
        });
    }

    // Prism подсвечивает только <code> внутри <pre>, редактор вставляет текст прямо в <pre>
    // Простое автоопределение языка: нужно для старых блоков без разметки
    function guessLanguage(text) {
        var sample = (text || '').trim();
        if (!sample) {
            return null;
        }

        if (/^\s*[\[{]/.test(sample)) {
            return 'json';
        }
        if (/^\s*</.test(sample)) {
            return 'markup';
        }
        if (/\b(select|insert\s+into|update\s+\w+\s+set|delete\s+from|create\s+table|alter\s+table)\b/i.test(sample)) {
            return 'sql';
        }
        if (/\b(public|private|protected|internal)\s+(static\s+)?(void|class|string|int|var|async|task)\b/i.test(sample) ||
            /^\s*using\s+System(\.|;)/m.test(sample)) {
            return 'csharp';
        }
        if (/\b(function|var|let|const)\b/.test(sample) || /=>/.test(sample)) {
            return 'javascript';
        }

        return null;
    }

    function autoDetectLanguages() {
        Array.prototype.forEach.call(getCodeBlocks(), function (pre) {
            if (!pre.classList.contains('language-none')) {
                return;
            }

            var guess = guessLanguage(pre.textContent);
            if (guess) {
                pre.classList.remove('language-none');
                pre.classList.add('language-' + guess);
            }
        });
    }
    function wrapCode() {
        Array.prototype.forEach.call(getCodeBlocks(), function (pre) {
            if (pre.querySelector('code')) {
                return;
            }

            var code = document.createElement('code');
            while (pre.firstChild) {
                code.appendChild(pre.firstChild);
            }
            pre.appendChild(code);
        });
    }

    function addLineNumbers() {
        Array.prototype.forEach.call(getCodeBlocks(), function (pre) {
            if (!pre.classList.contains('line-numbers')) {
                pre.classList.add('line-numbers');
            }
        });
    }

    function addCopyButtons() {
        Array.prototype.forEach.call(getCodeBlocks(), function (pre) {
            if (pre.getAttribute('data-copy-ready')) {
                return;
            }
            pre.setAttribute('data-copy-ready', '1');

            var wrapper = document.createElement('div');
            wrapper.className = 'codeblock';

            var button = document.createElement('button');
            button.type = 'button';
            button.className = 'code-copy';
            button.textContent = 'Копировать';

            button.addEventListener('click', function () {
                var code = pre.querySelector('code');
                var text = code ? code.textContent : pre.textContent;

                function done() {
                    button.textContent = 'Скопировано';
                    setTimeout(function () {
                        button.textContent = 'Копировать';
                    }, 1500);
                }

                if (navigator.clipboard && navigator.clipboard.writeText) {
                    navigator.clipboard.writeText(text).then(done, done);
                } else {
                    var area = document.createElement('textarea');
                    area.value = text;
                    document.body.appendChild(area);
                    area.select();
                    try { document.execCommand('copy'); } catch (e) { }
                    document.body.removeChild(area);
                    done();
                }
            });

            pre.parentNode.insertBefore(wrapper, pre);
            wrapper.appendChild(button);
            wrapper.appendChild(pre);
        });
    }

    function highlight() {
        if (window.Prism) {
            window.Prism.highlightAll();
        }
    }

    // При печати раскрываем все спойлеры
    window.addEventListener('beforeprint', function () {
        Array.prototype.forEach.call(document.querySelectorAll('details.spoiler'), function (details) {
            details.open = true;
        });
    });

    document.addEventListener('DOMContentLoaded', function () {
        if (!getCodeBlocks().length && !document.querySelector('details.spoiler')) {
            return;
        }

        collapseLongCode();
        wrapCode();
        autoDetectLanguages();
        addLineNumbers();
        highlight();
        addCopyButtons();
    });
})();
