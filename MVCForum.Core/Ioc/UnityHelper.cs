namespace MvcForum.Core.Ioc
{
    using System;
    using Microsoft.Extensions.DependencyInjection;

    public class ServiceResolver
    {
        private readonly IServiceProvider _provider;

        public ServiceResolver(IServiceProvider provider)
        {
            _provider = provider;
        }

        public T Resolve<T>()
        {
            var service = _provider.GetService<T>();
            if (service != null)
            {
                return service;
            }
            return ActivatorUtilities.CreateInstance<T>(_provider);
        }

        public object Resolve(Type serviceType)
        {
            var service = _provider.GetService(serviceType);
            if (service != null)
            {
                return service;
            }
            return ActivatorUtilities.CreateInstance(_provider, serviceType);
        }
    }

    public static class UnityHelper
    {
        private static IServiceProvider _root;
        private static IServiceScope _fallbackScope;

        public static void SetRoot(IServiceProvider provider)
        {
            _root = provider;
            _fallbackScope = provider.CreateScope();
        }

        public static ServiceResolver Container
        {
            get
            {
                var current = System.Web.HttpContextBridge.AspNetCore?.RequestServices;
                return new ServiceResolver(current ?? _fallbackScope.ServiceProvider);
            }
        }
    }
}
