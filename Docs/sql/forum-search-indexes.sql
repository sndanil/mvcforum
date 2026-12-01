drop index if exists ix_post_content_trgm;
drop index if exists ix_topic_name_trgm;

create index ix_post_content_trgm on "Post" using gin ((lower(("PostContent")::text)) gin_trgm_ops);
create index ix_topic_name_trgm on "Topic" using gin ((lower(("Name")::text)) gin_trgm_ops);

analyze "Post";
analyze "Topic";

\echo '=== план запроса поиска ==='
explain (costs off) select "Id" from "Post" where lower("PostContent") like '%рмк%';
