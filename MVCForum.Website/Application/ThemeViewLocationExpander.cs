namespace MvcForum.Web.Application
{
    using System.Collections.Generic;
    using System.Linq;
    using Core.Interfaces.Services;
    using Microsoft.AspNetCore.Mvc.Razor;
    using Microsoft.Extensions.DependencyInjection;

    public class ThemeViewLocationExpander : IViewLocationExpander
    {
        public void PopulateValues(ViewLocationExpanderContext context)
        {
            var settings = context.ActionContext.HttpContext.RequestServices.GetService(typeof(ISettingsService)) as ISettingsService;
            context.Values["theme"] = settings?.GetSettings()?.Theme ?? "Metro";
        }

        public IEnumerable<string> ExpandViewLocations(ViewLocationExpanderContext context, IEnumerable<string> viewLocations)
        {
            var theme = context.Values.TryGetValue("theme", out var value) ? value : "Metro";
            var themed = new[]
            {
                $"/Themes/{theme}/Views/{{1}}/{{0}}.cshtml",
                $"/Themes/{theme}/Views/Shared/{{0}}.cshtml",
                $"/Themes/{theme}/Views/{{0}}.cshtml"
            };
            return themed.Concat(viewLocations);
        }
    }
}
