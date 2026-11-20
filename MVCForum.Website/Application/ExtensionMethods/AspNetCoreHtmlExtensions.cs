namespace MvcForum.Web.Application.ExtensionMethods
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Reflection;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Html;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Abstractions;
    using Microsoft.AspNetCore.Mvc.Controllers;
    using Microsoft.AspNetCore.Mvc.Infrastructure;
    using Microsoft.AspNetCore.Mvc.ModelBinding;
    using Microsoft.AspNetCore.Mvc.Rendering;
    using Microsoft.AspNetCore.Mvc.Routing;
    using Microsoft.AspNetCore.Mvc.ViewEngines;
    using Microsoft.AspNetCore.Mvc.ViewFeatures;
    using Microsoft.AspNetCore.Routing;
    using Microsoft.Extensions.DependencyInjection;

    public static class AspNetCoreHtmlExtensions
    {
        public static string GetRequiredString(this RouteData routeData, string key)
        {
            if (routeData?.Values != null && routeData.Values.TryGetValue(key, out var value) && value != null)
            {
                return value.ToString();
            }
            if (routeData?.Values != null)
            {
                var match = routeData.Values.FirstOrDefault(pair => string.Equals(pair.Key, key, StringComparison.OrdinalIgnoreCase));
                if (match.Value != null)
                {
                    return match.Value.ToString();
                }
            }
            return string.Empty;
        }

        public static IDisposable AjaxBeginForm(this IHtmlHelper html, string actionName, string controllerName, object routeValues, AjaxOptions ajaxOptions, object htmlAttributes = null)
        {
            var url = html.ViewContext.HttpContext.RequestServices.GetRequiredService<IUrlHelperFactory>().GetUrlHelper(html.ViewContext).Action(actionName, controllerName, routeValues) ?? string.Empty;
            var attributes = HtmlHelper.AnonymousObjectToHtmlAttributes(htmlAttributes);
            html.ViewContext.Writer.Write("<form action=\"");
            html.ViewContext.Writer.Write(url);
            html.ViewContext.Writer.Write("\" method=\"");
            html.ViewContext.Writer.Write(ajaxOptions?.HttpMethod ?? "post");
            html.ViewContext.Writer.Write("\" data-ajax=\"true\"");
            if (!string.IsNullOrEmpty(ajaxOptions?.UpdateTargetId))
            {
                html.ViewContext.Writer.Write(" data-ajax-update=\"#" + ajaxOptions.UpdateTargetId + "\" data-ajax-mode=\"replace\"");
            }
            if (!string.IsNullOrEmpty(ajaxOptions?.LoadingElementId))
            {
                html.ViewContext.Writer.Write(" data-ajax-loading=\"#" + ajaxOptions.LoadingElementId + "\"");
            }
            if (!string.IsNullOrEmpty(ajaxOptions?.OnBegin))
            {
                html.ViewContext.Writer.Write(" data-ajax-begin=\"" + ajaxOptions.OnBegin + "\"");
            }
            if (!string.IsNullOrEmpty(ajaxOptions?.OnSuccess))
            {
                html.ViewContext.Writer.Write(" data-ajax-success=\"" + ajaxOptions.OnSuccess + "\"");
            }
            if (!string.IsNullOrEmpty(ajaxOptions?.OnFailure))
            {
                html.ViewContext.Writer.Write(" data-ajax-failure=\"" + ajaxOptions.OnFailure + "\"");
            }
            foreach (var attribute in attributes)
            {
                html.ViewContext.Writer.Write(" " + attribute.Key.Replace("_", "") + "=\"" + attribute.Value + "\"");
            }
            html.ViewContext.Writer.Write(">");
            return new FormCloser(html.ViewContext.Writer);
        }

        public static IHtmlContent Action(this IHtmlHelper html, string actionName)
        {
            return InvokeChild(html, actionName, null, null);
        }

        public static IHtmlContent Action(this IHtmlHelper html, string actionName, object routeValues)
        {
            return InvokeChild(html, actionName, null, routeValues);
        }

        public static IHtmlContent Action(this IHtmlHelper html, string actionName, string controllerName)
        {
            return InvokeChild(html, actionName, controllerName, null);
        }

        public static IHtmlContent Action(this IHtmlHelper html, string actionName, string controllerName, object routeValues)
        {
            return InvokeChild(html, actionName, controllerName, routeValues);
        }

        private static IHtmlContent InvokeChild(IHtmlHelper html, string actionName, string controllerName, object routeValues)
        {
            var http = html.ViewContext.HttpContext;
            var values = new RouteValueDictionary(routeValues);
            controllerName ??= html.ViewContext.RouteData.Values["controller"]?.ToString();
            var area = values.TryGetValue("area", out var areaValue) ? areaValue?.ToString() : html.ViewContext.RouteData.Values["area"]?.ToString();
            var controllerType = FindController(controllerName, area);
            if (controllerType == null)
            {
                return new HtmlString(string.Empty);
            }

            var controller = (Controller)ActivatorUtilities.CreateInstance(http.RequestServices, controllerType);
            var routeData = new RouteData();
            routeData.Values["controller"] = controllerName;
            routeData.Values["action"] = actionName;
            if (!string.IsNullOrEmpty(area))
            {
                routeData.Values["area"] = area;
            }
            foreach (var pair in values)
            {
                routeData.Values[pair.Key] = pair.Value;
            }
            var descriptor = new ControllerActionDescriptor
            {
                ControllerName = controllerName,
                ActionName = actionName,
                ControllerTypeInfo = controllerType.GetTypeInfo()
            };
            var actionContext = new ActionContext(http, routeData, descriptor);
            controller.ControllerContext = new ControllerContext(actionContext);
            controller.TempData = http.RequestServices.GetRequiredService<ITempDataDictionaryFactory>().GetTempData(http);

            var method = controllerType.GetMethods(BindingFlags.Instance | BindingFlags.Public)
                .Where(candidate => string.Equals(candidate.Name, actionName, StringComparison.OrdinalIgnoreCase) && candidate.DeclaringType != typeof(Controller))
                .OrderByDescending(candidate => candidate.GetParameters().Length)
                .FirstOrDefault();
            if (method == null)
            {
                return new HtmlString(string.Empty);
            }

            var args = method.GetParameters().Select(parameter => Bind(parameter, values)).ToArray();
            object result;
            using (ChildActionContext.Enter())
            {
                result = method.Invoke(controller, args);
            }
            if (result is Task task)
            {
                task.GetAwaiter().GetResult();
                var resultProperty = task.GetType().GetProperty("Result");
                result = resultProperty?.GetValue(task);
            }
            return RenderResult(http, controller, result);
        }

        private static object Bind(ParameterInfo parameter, RouteValueDictionary values)
        {
            var match = values.FirstOrDefault(pair => string.Equals(pair.Key, parameter.Name, StringComparison.OrdinalIgnoreCase));
            if (string.IsNullOrEmpty(match.Key) || match.Value == null)
            {
                if (parameter.HasDefaultValue)
                {
                    return parameter.DefaultValue;
                }
                return parameter.ParameterType.IsValueType ? Activator.CreateInstance(parameter.ParameterType) : null;
            }
            var target = Nullable.GetUnderlyingType(parameter.ParameterType) ?? parameter.ParameterType;
            if (target.IsInstanceOfType(match.Value))
            {
                return match.Value;
            }
            return Convert.ChangeType(match.Value, target);
        }

        private static Type FindController(string controllerName, string area)
        {
            var expected = controllerName + "Controller";
            return typeof(Controllers.HomeController).Assembly.GetTypes().FirstOrDefault(type =>
                type.Name.Equals(expected, StringComparison.OrdinalIgnoreCase)
                && !type.IsAbstract
                && typeof(Controller).IsAssignableFrom(type)
                && (string.IsNullOrEmpty(area)
                    ? type.Namespace == null || type.Namespace.IndexOf(".Areas.", StringComparison.OrdinalIgnoreCase) < 0
                    : type.Namespace != null && type.Namespace.IndexOf(".Areas." + area, StringComparison.OrdinalIgnoreCase) >= 0));
        }

        private static IHtmlContent RenderResult(HttpContext http, Controller controller, object result)
        {
            switch (result)
            {
                case null:
                    return new HtmlString(string.Empty);
                case ContentResult content:
                    return new HtmlString(content.Content);
                case PartialViewResult partial:
                    return RenderView(http, controller, partial.ViewName, partial.ViewData, partial.TempData, false);
                case ViewResult view:
                    return RenderView(http, controller, view.ViewName, view.ViewData, view.TempData, false);
                default:
                    return new HtmlString(string.Empty);
            }
        }

        private static IHtmlContent RenderView(HttpContext http, Controller controller, string viewName, ViewDataDictionary viewData, ITempDataDictionary tempData, bool mainPage)
        {
            viewName ??= controller.ControllerContext.ActionDescriptor.ActionName;
            var engine = http.RequestServices.GetRequiredService<ICompositeViewEngine>();
            var found = engine.FindView(controller.ControllerContext, viewName, mainPage);
            if (!found.Success)
            {
                return new HtmlString(string.Empty);
            }
            using (var writer = new StringWriter())
            {
                var context = new ViewContext(controller.ControllerContext, found.View, viewData ?? controller.ViewData, tempData ?? controller.TempData, writer, new HtmlHelperOptions());
                found.View.RenderAsync(context).GetAwaiter().GetResult();
                return new HtmlString(writer.ToString());
            }
        }

        private sealed class FormCloser : IDisposable
        {
            private readonly TextWriter _writer;
            private bool _disposed;
            public FormCloser(TextWriter writer) => _writer = writer;
            public void Dispose()
            {
                if (_disposed)
                {
                    return;
                }
                _disposed = true;
                _writer.Write("</form>");
            }
        }
    }

    public class AjaxOptions
    {
        public string HttpMethod { get; set; }
        public string LoadingElementId { get; set; }
        public string OnSuccess { get; set; }
        public string OnFailure { get; set; }
        public string UpdateTargetId { get; set; }
        public string OnBegin { get; set; }
    }
}
