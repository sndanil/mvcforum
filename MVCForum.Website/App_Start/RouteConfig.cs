namespace MvcForum.Web
{
    using Core;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Routing;

    public static class RouteConfig
    {
        public static void MapForumRoutes(this IEndpointRouteBuilder endpoints)
        {
            var config = ForumConfiguration.Instance;
            endpoints.MapControllerRoute(
                "categoryRssUrls",
                config.CategoryUrlIdentifier + "/rss/{slug?}",
                new { controller = "Category", action = "CategoryRss" });
            endpoints.MapControllerRoute(
                "categoryUrls",
                config.CategoryUrlIdentifier + "/{slug?}",
                new { controller = "Category", action = "Show" });
            endpoints.MapControllerRoute(
                "topicLastPost",
                config.TopicUrlIdentifier + "/{slug}/last",
                new { controller = "Topic", action = "LastPost" });
            endpoints.MapControllerRoute(
                "topicUrls",
                config.TopicUrlIdentifier + "/{slug?}",
                new { controller = "Topic", action = "Show" });
            endpoints.MapControllerRoute(
                "memberUrls",
                config.MemberUrlIdentifier + "/{slug?}",
                new { controller = "Members", action = "GetByName" });
            endpoints.MapControllerRoute(
                "tagUrls",
                config.TagsUrlIdentifier + "/{tag?}",
                new { controller = "Topic", action = "TopicsByTag" });
            endpoints.MapControllerRoute("topicXmlSitemap", "topicxmlsitemap", new { controller = "Home", action = "GoogleSitemap" });
            endpoints.MapControllerRoute("categoryXmlSitemap", "categoryxmlsitemap", new { controller = "Home", action = "GoogleCategorySitemap" });
            endpoints.MapControllerRoute("memberXmlSitemap", "memberxmlsitemap", new { controller = "Home", action = "GoogleMemberSitemap" });
            endpoints.MapControllerRoute(
                "areas",
                "{area:exists}/{controller=Admin}/{action=Index}/{id?}");
            endpoints.MapControllerRoute(
                "default",
                "{controller=Home}/{action=Index}/{id?}");
        }
    }
}
