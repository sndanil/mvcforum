import os
import re

ROOT = '/opt/mvcforum'
VIEW_DIRS = [os.path.join(ROOT, 'Views'), os.path.join(ROOT, 'Areas')]

# шаблон: строки вида "~/Content/...." внутри кавычек
pattern = re.compile(r'"~/([^"{}]+)"')

missing = []
checked = 0

for base in VIEW_DIRS:
    for dirpath, _, filenames in os.walk(base):
        for name in filenames:
            if not name.endswith('.cshtml'):
                continue
            path = os.path.join(dirpath, name)
            try:
                text = open(path, encoding='utf-8', errors='replace').read()
            except OSError:
                continue
            for match in pattern.finditer(text):
                relative = match.group(1)
                if '{' in relative or '}' in relative:
                    continue
                # отбрасываем параметры url
                target = os.path.join(ROOT, relative.split('?')[0])
                checked += 1
                if not os.path.exists(target):
                    missing.append((path.replace(ROOT + '/', ''), relative))

print('проверено путей:', checked)
print('не найдено (с учётом регистра):', len(missing))
for view, relative in missing[:40]:
    print('  %-60s %s' % (view, relative))
