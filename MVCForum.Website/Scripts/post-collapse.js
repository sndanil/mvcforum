// Сворачивание длинных сообщений.
//
// Сообщение выше порога (по умолчанию 300 px, на телефонах 220 px) показывается
// свёрнутым с кнопкой «Показать полностью». Состояние запоминается в localStorage
// на сутки, сообщение из якоря (#postcontent-<id>) разворачивается сразу.
(function () {
    'use strict';

    var STORAGE_KEY = 'forum.postCollapse.expanded';
    var TOGGLE_TEXT_COLLAPSED = 'Показать полностью';
    var TOGGLE_TEXT_EXPANDED = 'Свернуть';

    function configuredHeight() {
        var value = parseInt(window.forumPostCollapseHeight, 10);
        return value > 0 ? value : 300;
    }

    function limitValue() {
        var base = configuredHeight();
        var isMobile = window.matchMedia('(max-width: 767px)').matches;
        return isMobile ? Math.min(220, base) : base;
    }

    function readStore() {
        try {
            var raw = JSON.parse(window.localStorage.getItem(STORAGE_KEY) || '{}');
            var now = Date.now();
            var result = {};
            Object.keys(raw).forEach(function (key) {
                if (now - raw[key] < 24 * 60 * 60 * 1000) {
                    result[key] = raw[key];
                }
            });
            return result;
        } catch (e) {
            return {};
        }
    }

    function writeStore(store) {
        try {
            window.localStorage.setItem(STORAGE_KEY, JSON.stringify(store));
        } catch (e) {
            // приватный режим — просто не запоминаем
        }
    }

    function setExpanded(post, button, expanded, persist) {
        post.classList.toggle('is-expanded', expanded);
        if (button) {
            button.textContent = expanded ? TOGGLE_TEXT_EXPANDED : TOGGLE_TEXT_COLLAPSED;
            button.setAttribute('aria-expanded', expanded ? 'true' : 'false');
        }
        if (persist !== false) {
            var store = readStore();
            var id = post.getAttribute('data-post-id');
            if (expanded) {
                store[id] = Date.now();
            } else {
                delete store[id];
            }
            writeStore(store);
        }
    }

    function createToggle(post) {
        var button = document.createElement('button');
        button.type = 'button';
        button.className = 'postcollapse-toggle';
        button.textContent = TOGGLE_TEXT_COLLAPSED;
        button.setAttribute('aria-expanded', 'false');
        button.setAttribute('aria-controls', post.id);
        button.__post = post;
        button.addEventListener('click', function () {
            setExpanded(post, button, !post.classList.contains('is-expanded'), true);
        });
        post.parentNode.insertBefore(button, post.nextSibling);
        return button;
    }

    function findToggle(post) {
        var node = post.nextSibling;
        while (node && !(node.classList && node.classList.contains('postcollapse-toggle'))) {
            node = node.nextSibling;
        }
        return node;
    }

    var buttons = [];

    function apply(post, store) {
        if (post.getAttribute('data-expanded') === 'true') {
            return;
        }

        var height = limitValue();
        post.style.setProperty('--post-collapse-height', height + 'px');

        var collapsible = post.classList.contains('is-collapsible');
        var needed = post.scrollHeight > height;

        if (needed && !collapsible) {
            post.classList.add('is-collapsible');
            var button = createToggle(post);
            buttons.push(button);
            setExpanded(post, button, !!store[post.getAttribute('data-post-id')], false);
        }
    }

    function watchImages(post, store) {
        var images = post.querySelectorAll('img');
        Array.prototype.forEach.call(images, function (img) {
            if (img.complete) {
                return;
            }
            // картинка догрузилась — высота изменилась, пересчитываем
            img.addEventListener('load', function () {
                apply(post, store);
            }, { once: true });
        });
    }

    function createToolbar(list) {
        var firstPost = document.querySelector('.post');
        if (!firstPost || !firstPost.parentNode) {
            return;
        }

        var toolbar = document.createElement('div');
        toolbar.className = 'postcollapse-toolbar';

        var expandAll = document.createElement('button');
        expandAll.type = 'button';
        expandAll.textContent = 'Развернуть все';
        expandAll.addEventListener('click', function () {
            list.forEach(function (button) {
                setExpanded(button.__post, button, true, true);
            });
        });

        var collapseAll = document.createElement('button');
        collapseAll.type = 'button';
        collapseAll.textContent = 'Свернуть все';
        collapseAll.addEventListener('click', function () {
            list.forEach(function (button) {
                setExpanded(button.__post, button, false, true);
            });
        });

        toolbar.appendChild(expandAll);
        toolbar.appendChild(collapseAll);
        firstPost.parentNode.insertBefore(toolbar, firstPost);
    }

    function expandFromHash() {
        var match = /^#postcontent-(.+)$/.exec(window.location.hash || '');
        if (!match) {
            return;
        }

        var post = document.getElementById('postcontent-' + match[1]);
        if (!post || !post.classList.contains('is-collapsible')) {
            return;
        }

        setExpanded(post, findToggle(post), true, true);
    }

    function init() {
        if (window.forumCollapseLongPosts === false) {
            return;
        }

        var store = readStore();
        var posts = Array.prototype.slice.call(document.querySelectorAll('.postcontent[data-post-id]'));
        if (posts.length === 0) {
            return;
        }

        posts.forEach(function (post) {
            apply(post, store);
            watchImages(post, store);
        });

        if (buttons.length > 1) {
            createToolbar(buttons);
        }

        expandFromHash();

        // при изменении ширины окна порог может поменяться (мобильный режим)
        var resizeTimer = null;
        window.addEventListener('resize', function () {
            if (resizeTimer) {
                clearTimeout(resizeTimer);
            }
            resizeTimer = setTimeout(function () {
                posts.forEach(function (post) {
                    apply(post, store);
                });
            }, 200);
        });
    }

    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', init);
    } else {
        init();
    }

    // на случай, если картинки догрузились позже — пересчитываем после полной загрузки
    window.addEventListener('load', function () {
        var store = readStore();
        Array.prototype.forEach.call(document.querySelectorAll('.postcontent[data-post-id]'), function (post) {
            apply(post, store);
        });
    });
})();
