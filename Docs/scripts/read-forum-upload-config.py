import re

config = open('/opt/mvcforum/App_Data/forum.config', encoding='utf-8-sig', errors='replace').read()
for key in ('FileUploadAllowedExtensions', 'FileUploadMaximumFileSizeInBytes', 'PermissionAttachFiles'):
    m = re.search(r'key="%s"\s+value="([^"]*)"' % key, config)
    print('%-32s %s' % (key, m.group(1) if m else '—'))
