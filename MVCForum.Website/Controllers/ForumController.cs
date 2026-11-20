namespace MvcForum.Web.Controllers
{
    using System.Web;
    using Microsoft.AspNetCore.Mvc;

    public class ForumController : Controller
    {
        public new LegacyHttpRequest Request => new LegacyHttpRequest(base.Request);

        public new LegacyHttpResponse Response => new LegacyHttpResponse(base.Response);

        public new ObjectSession Session => ObjectSession.For(HttpContext);

        protected NotFoundResult HttpNotFound() => NotFound();

        protected NotFoundResult HttpNotFound(string statusDescription) => NotFound();
    }
}
