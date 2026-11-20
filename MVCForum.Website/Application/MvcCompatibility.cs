namespace Microsoft.AspNetCore.Mvc
{
    using System;

    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class OutputCacheAttribute : Attribute
    {
        public int Duration { get; set; }
    }
}

namespace MvcForum.Web.Application
{
    using System.Linq;
    using Core.Constants;
    using Core.Interfaces.Services;
    using Microsoft.AspNetCore.Mvc.Filters;
    using Microsoft.AspNetCore.Mvc.ViewFeatures;
    using Microsoft.Extensions.DependencyInjection;
    using Newtonsoft.Json;
    using ViewModels;

    public sealed class JsonTempDataFilter : IResultFilter
    {
        public void OnResultExecuting(ResultExecutingContext context)
        {
        }

        public void OnResultExecuted(ResultExecutedContext context)
        {
            var tempData = context.HttpContext.RequestServices.GetService<ITempDataDictionaryFactory>()
                ?.GetTempData(context.HttpContext);
            if (tempData == null)
            {
                return;
            }

            foreach (var key in tempData.Keys.ToList())
            {
                if (tempData.Peek(key) is GenericMessageViewModel message)
                {
                    tempData[key] = JsonConvert.SerializeObject(message);
                }
            }
        }
    }

    public sealed class LogExceptionFilter : IExceptionFilter
    {
        public void OnException(ExceptionContext context)
        {
            context.HttpContext.RequestServices.GetService<ILoggingService>()?.Error(context.Exception);
        }
    }
}

namespace MvcForum.Web.Application
{
    using System;
    using System.Threading;

    public static class ChildActionContext
    {
        private static readonly AsyncLocal<bool> Active = new AsyncLocal<bool>();

        public static bool IsActive => Active.Value;

        public static IDisposable Enter()
        {
            var previous = Active.Value;
            Active.Value = true;
            return new Popper(() => Active.Value = previous);
        }

        private sealed class Popper : IDisposable
        {
            private readonly Action _done;
            public Popper(Action done) => _done = done;
            public void Dispose() => _done();
        }
    }
}
