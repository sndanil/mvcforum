namespace MvcForum.Web.Application.CustomActionResults
{
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Rendering;
    using Microsoft.AspNetCore.Mvc.Filters;

    /// This is used to create an html "page" that is dropped into an iframe, as part
    /// of the asynchronous server calls made during a file upload. The JSON data
    /// placed in the page is the result information following processing
    /// of the uploaded file.
    /// Acknowledgement: http://www.dustinhorne.com/post/2011/11/16/AJAX-File-Uploads-with-jQuery-and-MVC-3.aspx
    public class WrappedJsonResult : JsonResult
    {
        public WrappedJsonResult() : base(null)
        {
        }

        public object Data
        {
            get => Value;
            set => Value = value;
        }

        public override async System.Threading.Tasks.Task ExecuteResultAsync(ActionContext context)
        {
            var response = context.HttpContext.Response;
            response.ContentType = "text/html; charset=utf-8";
            var json = Newtonsoft.Json.JsonConvert.SerializeObject(Value);
            var html = "<html><body><textarea id=\"jsonResult\" name=\"jsonResult\">"
                       + System.Net.WebUtility.HtmlEncode(json)
                       + "</textarea></body></html>";
            await response.WriteAsync(html);
        }
    }
}