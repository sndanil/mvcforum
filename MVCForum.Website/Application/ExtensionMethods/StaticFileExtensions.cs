namespace MvcForum.Web.Application.ExtensionMethods
{
    using System.IO;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Mvc.Rendering;
    using Microsoft.Extensions.DependencyInjection;

    /// <summary>
    /// Ссылка на статический файл с версией по времени изменения.
    /// Встроенный asp-append-version не работает: статика раздаётся из корня
    /// приложения, а не из wwwroot, поэтому TagHelper не находит файл.
    /// </summary>
    public static class StaticFileExtensions
    {
        public static string StaticFile(this IHtmlHelper html, string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return path;
            }

            var relative = path.TrimStart('~', '/');
            var url = "/" + relative;

            var environment = html.ViewContext.HttpContext.RequestServices
                .GetService(typeof(IWebHostEnvironment)) as IWebHostEnvironment;

            if (environment == null)
            {
                return url;
            }

            var physical = Path.Combine(environment.ContentRootPath, relative.Replace('/', Path.DirectorySeparatorChar));
            if (File.Exists(physical))
            {
                url += "?v=" + File.GetLastWriteTimeUtc(physical).Ticks;
            }

            return url;
        }
    }
}
