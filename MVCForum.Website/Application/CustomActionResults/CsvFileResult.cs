namespace MvcForum.Web.Application.CustomActionResults
{
    using System.Linq;
    using System.Text;
    using System.Web;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Rendering;
    using Microsoft.AspNetCore.Mvc.Filters;

    public class CsvFileResult : FileResult
    {
        public CsvFileResult()
            : base("text/csv")
        {
        }

        public override async System.Threading.Tasks.Task ExecuteResultAsync(ActionContext context)
        {
            context.HttpContext.Response.ContentType = ContentType;
            if (!string.IsNullOrWhiteSpace(FileDownloadName))
            {
                context.HttpContext.Response.Headers.ContentDisposition = "attachment; filename=" + FileDownloadName;
            }
            if (!string.IsNullOrWhiteSpace(Body))
            {
                var data = Encoding.UTF8.GetBytes(Body);
                var result = Encoding.UTF8.GetPreamble().Concat(data).ToArray();
                await context.HttpContext.Response.Body.WriteAsync(result, 0, result.Length);
            }
        }

        public string Body { get; set; }
    }
}