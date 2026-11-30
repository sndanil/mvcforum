// Переключение светлой и тёмной темы.
// Режимы: «как в системе» (по умолчанию), «светлая», «тёмная». Выбор хранится
// в localStorage, сам атрибут data-theme на <html> ставится ещё в <head>,
// чтобы не было мигания светлой темы.
(function () {
    'use strict';

    var STORAGE_KEY = 'forum.theme';
    var MODES = ['system', 'light', 'dark'];
    var LABELS = {
        system: 'Тема: как в системе',
        light: 'Тема: светлая',
        dark: 'Тема: тёмная'
    };

    function storedMode() {
        try {
            var value = window.localStorage.getItem(STORAGE_KEY);
            return MODES.indexOf(value) >= 0 ? value : 'system';
        } catch (e) {
            return 'system';
        }
    }

    function systemTheme() {
        return window.matchMedia('(prefers-color-scheme: dark)').matches ? 'dark' : 'light';
    }

    function apply(mode) {
        var theme = mode === 'system' ? systemTheme() : mode;
        document.documentElement.setAttribute('data-theme', theme);

        var label = document.querySelector('.theme-toggle-label');
        if (label) {
            label.textContent = LABELS[mode];
        }

        var button = document.querySelector('.theme-toggle');
        if (button) {
            button.setAttribute('data-mode', mode);
        }

        // сообщаем остальным скриптам (редактор и т.п.), что тема сменилась
        try {
            document.dispatchEvent(new CustomEvent('forum:themechange', { detail: { theme: theme, mode: mode } }));
        } catch (e) {
            // старые браузеры — просто пропускаем
        }
    }

    function setMode(mode) {
        try {
            window.localStorage.setItem(STORAGE_KEY, mode);
        } catch (e) {
            // приватный режим — тема применится, но не запомнится
        }
        apply(mode);
    }

    function init() {
        var button = document.querySelector('.theme-toggle');
        if (!button) {
            return;
        }

        // ссылка вида ?theme=dark принудительно включает тему и запоминает выбор
        var forced = new URLSearchParams(window.location.search).get('theme');
        if (forced === 'light' || forced === 'dark') {
            setMode(forced);
        } else {
            apply(storedMode());
        }

        button.addEventListener('click', function (event) {
            event.preventDefault();
            var current = storedMode();
            var next = MODES[(MODES.indexOf(current) + 1) % MODES.length];
            setMode(next);
        });

        // пока выбран режим «как в системе», следим за сменой темы в ОС
        var query = window.matchMedia('(prefers-color-scheme: dark)');
        var onChange = function () {
            if (storedMode() === 'system') {
                apply('system');
            }
        };
        if (query.addEventListener) {
            query.addEventListener('change', onChange);
        } else if (query.addListener) {
            query.addListener(onChange);
        }
    }

    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', init);
    } else {
        init();
    }
})();
