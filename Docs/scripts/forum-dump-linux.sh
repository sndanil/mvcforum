#!/bin/bash
set -eu

echo "--- размер базы на Linux ---"
sudo -u postgres psql -d mvcforum -tAc "select pg_size_pretty(pg_database_size('mvcforum'))"

echo "--- дамп ---"
sudo -u postgres pg_dump -Fc -d mvcforum -f /tmp/mvcforum_linux.dump
ls -lh /tmp/mvcforum_linux.dump

echo "--- объектов в дампе ---"
sudo -u postgres pg_restore -l /tmp/mvcforum_linux.dump | grep -c '^[0-9]'

echo "--- ключевые строки дампа ---"
sudo -u postgres pg_restore -l /tmp/mvcforum_linux.dump | grep -E 'EXTENSION|SCHEMA|MIGRATION' | head -8
