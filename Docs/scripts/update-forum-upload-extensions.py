import re

path = '/opt/mvcforum/App_Data/forum.config'
value = ('jpg,jpeg,png,gif,pdf,zip,rar,7z,doc,docx,xls,xlsx,txt,csv,'
         'form,tcr,json,md,object,cs,int,localization,csproj,xml,tcrp,rt,sln,'
         'role,domain,wizard,app,reg,marker,tips,perm,modules')

with open(path, encoding='utf-8-sig') as f:
    text = f.read()

pattern = re.compile(r'(<setting key="FileUploadAllowedExtensions"\s+value=")([^"]*)(")')
match = pattern.search(text)
if not match:
    print('строка не найдена')
    raise SystemExit(1)

old = match.group(2)
text = text[:match.start(2)] + value + text[match.end(2):]

with open(path, 'w', encoding='utf-8') as f:
    f.write(text)

print('было :', old)
print('стало:', value)
