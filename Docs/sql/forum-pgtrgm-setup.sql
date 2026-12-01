\echo '=== создаём pg_trgm суперпользователем ==='
create extension if not exists pg_trgm;

\echo '=== проверяем, что может обычная роль приложения ==='
set role mvcforum;
create extension if not exists pg_trgm;
reset role;
