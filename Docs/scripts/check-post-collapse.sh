#!/bin/bash
set -u
BASE=http://127.0.0.1:5001

echo "--- миграция и колонка ---"
sudo -u postgres psql -d mvcforum -tAc "select \"MigrationId\" from \"__EFMigrationsHistory\" order by 1" | sed 's/^/  /'
sudo -u postgres psql -d mvcforum -tAc "select column_name, data_type from information_schema.columns where table_name='Post' and column_name='AlwaysExpanded'" | sed 's/^/  /'

echo "--- страница темы ---"
SLUG=$(python3 -c "import urllib.parse; print(urllib.parse.quote('тестовая-версия-2-0'))")
curl -sS -o /tmp/topic.html -w '  /thread -> %{http_code} %{size_download} байт\n' --max-time 60 "$BASE/thread/$SLUG"
python3 - <<'PY'
import re
html = open('/tmp/topic.html', encoding='utf-8', errors='replace').read()
print('  data-post-id:', len(re.findall(r'data-post-id="', html)))
print('  data-expanded:', len(re.findall(r'data-expanded="', html)))
print('  post-collapse.css:', 'post-collapse.css' in html)
print('  post-collapse.js:', 'post-collapse.js' in html)
m = re.search(r'forumPostCollapseHeight\s*=\s*([^;]+);', html)
print('  высота из настроек:', m.group(1).strip() if m else 'нет')
PY

echo "--- ассеты ---"
for u in /Content/post-collapse.css /Scripts/post-collapse.js; do
    printf '  %-30s %s\n' "$u" "$(curl -sS -o /dev/null -w '%{http_code}' --max-time 15 "$BASE$u")"
done

echo "--- остальные страницы ---"
for u in / /category/ /members/logon; do
    printf '  %-16s %s\n' "$u" "$(curl -sS -o /dev/null -w '%{http_code}' --max-time 30 "$BASE$u")"
done

echo "--- ошибки в журнале за 5 минут ---"
sudo journalctl -u mvcforum --since '5 min ago' --no-pager -o cat | grep -c 'Unhandled exception' || echo 0
