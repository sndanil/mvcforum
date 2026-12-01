#!/bin/bash
set -u
BASE=http://127.0.0.1:5001

check_page() {
    local path="$1"
    curl -sS --max-time 25 "$BASE$path" -o /tmp/page.html
    python3 - "$path" <<'PY'
import html as htmlmod
import re
import sys
import urllib.error
import urllib.parse
import urllib.request

path = sys.argv[1]
page = open('/tmp/page.html', encoding='utf-8', errors='replace').read()
urls = set()
for m in re.findall(r'(?:src|href)="([^"]+)"', page):
    m = htmlmod.unescape(m)
    if m.startswith(('http://', 'https://', '//', '#', 'mailto:', 'javascript:')):
        continue
    urls.add(m.split('#')[0])

base = 'http://127.0.0.1:5001'
bad = []
for u in sorted(urls):
    try:
        with urllib.request.urlopen(base + urllib.parse.quote(u, safe='/%?=&,;:'), timeout=10) as r:
            code = r.status
    except urllib.error.HTTPError as e:
        code = e.code
    except Exception as e:
        code = str(e)[:40]
    if code != 200:
        bad.append((code, u))

print('  %-14s URL: %d, не 200: %d' % (path, len(urls), len(bad)))
for code, u in bad[:10]:
    print('     ', code, u[:120])
PY
}

check_page "/"
check_page "/category/"
check_page "/members/logon"
