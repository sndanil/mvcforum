namespace MvcForum.Web.Application
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;
    using System.Web;
    using Microsoft.AspNetCore.Mvc.ModelBinding;

    public class PostedFileModelBinderProvider : IModelBinderProvider
    {
        public IModelBinder GetBinder(ModelBinderProviderContext context)
        {
            if (context.Metadata.ModelType == typeof(HttpPostedFileBase) || context.Metadata.ModelType == typeof(HttpPostedFileBase[]))
            {
                return new PostedFileModelBinder();
            }
            return null;
        }
    }

    public class PostedFileModelBinder : IModelBinder
    {
        public Task BindModelAsync(ModelBindingContext bindingContext)
        {
            var files = bindingContext.HttpContext.Request.HasFormContentType
                ? bindingContext.HttpContext.Request.Form.Files
                : null;
            if (files == null)
            {
                return Task.CompletedTask;
            }
            var name = bindingContext.ModelName;
            var matched = files.Where(file =>
                string.Equals(file.Name, name, StringComparison.OrdinalIgnoreCase) ||
                file.Name.StartsWith(name + "[", StringComparison.OrdinalIgnoreCase)).ToList();
            if (bindingContext.ModelType == typeof(HttpPostedFileBase))
            {
                var file = files.GetFile(name) ?? matched.FirstOrDefault();
                if (file != null)
                {
                    bindingContext.Result = ModelBindingResult.Success(new FormFileAdapter(file));
                }
                return Task.CompletedTask;
            }
            if (!matched.Any() && string.IsNullOrEmpty(name))
            {
                matched = files.ToList();
            }
            bindingContext.Result = ModelBindingResult.Success(matched.Select(file => (HttpPostedFileBase)new FormFileAdapter(file)).ToArray());
            return Task.CompletedTask;
        }
    }
}
