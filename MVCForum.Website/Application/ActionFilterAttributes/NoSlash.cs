namespace MvcForum.Web.Application.ActionFilterAttributes
{
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Rendering;
    using Microsoft.AspNetCore.Mvc.Filters;

    public class NoSlash : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            base.OnActionExecuting(filterContext);
            var request = filterContext.HttpContext.Request;
            var originalUrl = $"{request.Scheme}://{request.Host}{request.PathBase}{request.Path}{request.QueryString}";
            var newUrl = originalUrl.TrimEnd('/');
            if (originalUrl.Length != newUrl.Length && request.Path.Value != "/")
            {
                filterContext.HttpContext.Response.Redirect(newUrl);
            }
        }

        //===== Usage
        //[NoSlash] <<
        //[Route("robots.txt")]
        //public async Task<ActionResult> Robots()
        //{
        //    string robots = getRobotsContent();
        //    return Content(robots, "text/plain");
        //}
    }
}