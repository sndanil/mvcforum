#!/bin/bash
set -u

echo "--- сколько сообщений содержат рмк ---"
sudo -u postgres psql -d mvcforum -tAc "
select 'в постах: '||count(*) from \"Post\" where \"PostContent\" like '%рмк%'
union all select 'в названиях тем: '||count(*) from \"Topic\" where \"Name\" like '%рмк%'
union all select 'всего постов: '||count(*) from \"Post\""

echo "--- поиск на новом сайте ---"
for q in "рмк" "РМК" "упд" "тест"; do
  enc=$(python3 -c "import urllib.parse,sys; print(urllib.parse.quote(sys.argv[1]))" "$q")
  code=$(curl -sS -o /tmp/s1.html -w '%{http_code}' --max-time 25 "http://127.0.0.1:5001/search?term=$enc")
  links=$(grep -c '/thread/' /tmp/s1.html)
  total=$(grep -o 'Найдено[^<]*' /tmp/s1.html | head -1)
  printf '  term=%-6s код=%s ссылок=%s %s\n' "$q" "$code" "$links" "$total"
done

echo "--- поиск на старом сайте ---"
for q in "рмк" "упд"; do
  enc=$(python3 -c "import urllib.parse,sys; print(urllib.parse.quote(sys.argv[1]))" "$q")
  code=$(curl -k -sS -o /tmp/s2.html -w '%{http_code}' --max-time 25 --resolve community.kayala-soft.ru:443:192.168.0.138 "https://community.kayala-soft.ru/search?term=$enc")
  links=$(grep -c '/thread/' /tmp/s2.html)
  printf '  term=%-6s код=%s ссылок=%s\n' "$q" "$code" "$links"
done
