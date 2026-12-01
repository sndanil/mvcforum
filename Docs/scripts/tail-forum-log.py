import re

path = '/opt/mvcforum/App_Data/LogFile.txt'
lines = open(path, encoding='utf-8', errors='replace').read().splitlines()

print('строк:', len(lines))
print('\n=== последние 40 строк ===')
for line in lines[-40:]:
    print('  ', line[:220])
