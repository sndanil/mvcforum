namespace MvcForum.Core.Reflection
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Reflection;
    using System.Runtime.Loader;
    using System.Web.Hosting;
    using Interfaces;
    using Interfaces.Services;

    public class AssemblyProvider : IAssemblyProvider
    {
        private readonly ILoggingService _loggingService;

        public AssemblyProvider(ILoggingService loggingService)
        {
            _loggingService = loggingService;
            IsMvcForumCandidateAssembly = assembly => assembly != null;
        }

        public Func<Assembly, bool> IsMvcForumCandidateAssembly { get; set; }

        public IEnumerable<Assembly> GetAssemblies(string path)
        {
            return FindAssemblies(path);
        }

        public IEnumerable<Assembly> GetAssemblies(IEnumerable<string> paths)
        {
            var assemblies = new List<Assembly>();
            foreach (var path in paths)
            {
                assemblies.AddRange(FindAssemblies(path));
            }
            return assemblies;
        }

        private IEnumerable<Assembly> FindAssemblies(string path)
        {
            var assemblies = new List<Assembly>();
            if (!string.IsNullOrEmpty(path))
            {
                var folderPath = new DirectoryInfo(HostingEnvironment.MapPath(path));
                if (!folderPath.Exists)
                {
                    return assemblies;
                }
                foreach (var file in folderPath.GetFileSystemInfos("*.dll", SearchOption.AllDirectories))
                {
                    try
                    {
                        assemblies.Add(LoadPlugin(file.FullName));
                    }
                    catch (Exception ex)
                    {
                        _loggingService.Error(ex, "Error when trying to get assemblies via FindAssemblies");
                    }
                }
            }
            else
            {
                var entry = Assembly.GetEntryAssembly();
                if (entry == null)
                {
                    return assemblies;
                }
                foreach (var name in entry.GetReferencedAssemblies())
                {
                    try
                    {
                        var assembly = AssemblyLoadContext.Default.LoadFromAssemblyName(name);
                        if (IsMvcForumCandidateAssembly(assembly))
                        {
                            assemblies.Add(assembly);
                        }
                    }
                    catch (Exception ex)
                    {
                        _loggingService.Error(ex, $"Error loading assembly '{name.FullName}'");
                    }
                }
            }
            return assemblies;
        }

        private static Assembly LoadPlugin(string path)
        {
            var name = AssemblyName.GetAssemblyName(path);
            var loaded = AssemblyLoadContext.Default.Assemblies.FirstOrDefault(a => AssemblyName.ReferenceMatchesDefinition(a.GetName(), name));
            if (loaded != null)
            {
                return loaded;
            }
            return AssemblyLoadContext.Default.LoadFromAssemblyPath(path);
        }
    }
}
