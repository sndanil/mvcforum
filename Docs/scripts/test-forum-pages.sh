#!/bin/bash
set -u
BASE=http://127.0.0.1:5001

check() {
    local url="$1"
    local code
    code=$(curl -sS -o /tmp/x.html -w '%{http_code}' --max-time 20 "$BASE$url")
    printf '  %-52s %s %s байт\n' "$url" "$code" "$(stat -c %s /tmp/x.html)"
}

SLUG=$(python3 -c "import urllib.parse; print(urllib.parse.quote('тестовая-версия-2-0'))")
CAT=$(sudo -u postgres psql -d mvcforum -tAc 'select "Slug" from "Category" where "Slug" is not null limit 1' | tr -d ' ')
MEMBER=$(sudo -u postgres psql -d mvcforum -tAc 'select "UserName" from "MembershipUser" limit 1' | tr -d ' ')
MEMBERENC=$(python3 -c "import urllib.parse,sys; print(urllib.parse.quote(sys.argv[1]))" "$MEMBER")

echo "--- основные страницы ---"
check "/"
check "/thread/$SLUG"
check "/cat/$CAT"
check "/profile/$MEMBERENC"
check "/members/logon"
check "/search?searchterm=каяла"

echo "--- ошибки в логе приложения ---"
if [ -f /opt/mvcforum/App_Data/LogFile.txt ]; then
    grep -c "ERROR" /opt/mvcforum/App_Data/LogFile.txt 2>/dev/null | sed 's/^/  ERROR в LogFile.txt: /'
    tail -3 /opt/mvcforum/App_Data/LogFile.txt | cut -c1-160
fi
echo "--- journal ---"
sudo journalctl -u mvcforum -n 5 --no-pager -o cat | tail -5
