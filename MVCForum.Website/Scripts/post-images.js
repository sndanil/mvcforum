(function () {
    'use strict';

    var overlay;
    var imageEl;
    var counterEl;
    var captionEl;
    var prevBtn;
    var nextBtn;

    var items = [];
    var currentIndex = 0;
    var lastFocused = null;

    // В сообщениях картинки отдаются уменьшенными (?width=...), для просмотра нужен оригинал
    function originalSrc(src) {
        if (!src) {
            return src;
        }

        try {
            var url = new URL(src, window.location.href);
            url.searchParams.delete('width');
            url.searchParams.delete('height');
            url.searchParams.delete('upscale');
            var query = url.searchParams.toString();
            return url.pathname + (query ? '?' + query : '');
        } catch (error) {
            return src;
        }
    }
    // Смайлики не увеличиваем
    function isEmoticon(img) {
        var cls = img.getAttribute('class') || '';
        if (cls.indexOf('emoticon') >= 0) {
            return true;
        }
        return /\/emoticons\//i.test(img.getAttribute('src') || '');
    }

    function build() {
        overlay = document.createElement('div');
        overlay.className = 'plb';
        overlay.setAttribute('role', 'dialog');
        overlay.setAttribute('aria-modal', 'true');
        overlay.setAttribute('aria-label', 'Просмотр изображения');
        overlay.innerHTML =
            '<button type="button" class="plb-close" aria-label="Закрыть">&times;</button>' +
            '<button type="button" class="plb-nav plb-prev" aria-label="Предыдущая">&#8249;</button>' +
            '<img class="plb-image" alt="" />' +
            '<button type="button" class="plb-nav plb-next" aria-label="Следующая">&#8250;</button>' +
            '<div class="plb-counter"></div>' +
            '<div class="plb-caption" hidden></div>';

        document.body.appendChild(overlay);

        imageEl = overlay.querySelector('.plb-image');
        counterEl = overlay.querySelector('.plb-counter');
        captionEl = overlay.querySelector('.plb-caption');
        prevBtn = overlay.querySelector('.plb-prev');
        nextBtn = overlay.querySelector('.plb-next');

        overlay.querySelector('.plb-close').addEventListener('click', close);
        prevBtn.addEventListener('click', function () { show(currentIndex - 1); });
        nextBtn.addEventListener('click', function () { show(currentIndex + 1); });

        // клик по фону закрывает, по картинке — нет
        overlay.addEventListener('click', function (event) {
            if (event.target === overlay) {
                close();
            }
        });

        document.addEventListener('keydown', function (event) {
            if (!isOpen()) {
                return;
            }
            if (event.key === 'Escape') {
                close();
            } else if (event.key === 'ArrowLeft') {
                show(currentIndex - 1);
            } else if (event.key === 'ArrowRight') {
                show(currentIndex + 1);
            }
        });
    }

    function isOpen() {
        return overlay && overlay.classList.contains('plb-visible');
    }

    function show(index) {
        if (!items.length) {
            return;
        }

        currentIndex = (index + items.length) % items.length;
        var item = items[currentIndex];

        imageEl.setAttribute('src', item.src);
        imageEl.setAttribute('alt', item.alt || '');

        if (item.alt) {
            captionEl.textContent = item.alt;
            captionEl.hidden = false;
        } else {
            captionEl.hidden = true;
        }

        counterEl.textContent = (currentIndex + 1) + ' / ' + items.length;
    }

    function open(list, index) {
        if (!overlay) {
            build();
        }

        items = list;
        lastFocused = document.activeElement;
        show(index);

        overlay.classList.toggle('plb-many', items.length > 1);
        overlay.classList.add('plb-visible');
        document.body.classList.add('plb-open');

        nextBtn.focus();
    }

    function close() {
        if (!overlay) {
            return;
        }

        overlay.classList.remove('plb-visible');
        document.body.classList.remove('plb-open');
        imageEl.removeAttribute('src');

        if (lastFocused && lastFocused.focus) {
            lastFocused.focus();
        }
    }

    // Делегирование: работает и для сообщений, добавленных через AJAX
    document.addEventListener('click', function (event) {
        var img = event.target;
        if (!img || img.tagName !== 'IMG') {
            return;
        }

        var container = img.closest('.postcontent');
        if (!container || isEmoticon(img)) {
            return;
        }

        var images = Array.prototype.filter.call(container.querySelectorAll('img'), function (item) {
            return !isEmoticon(item);
        });

        if (!images.length) {
            return;
        }

        event.preventDefault();
        event.stopPropagation();

        var list = images.map(function (item) {
            return { src: originalSrc(item.getAttribute('src')), alt: item.getAttribute('alt') || '' };
        });

        open(list, Math.max(0, images.indexOf(img)));
    }, true);
})();
