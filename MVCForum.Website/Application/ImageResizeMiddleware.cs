namespace MvcForum.Web.Application
{
    using System;
    using System.IO;
    using System.Linq;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Http;
    using SixLabors.ImageSharp;
    using SixLabors.ImageSharp.Processing;

    public class ImageResizeMiddleware
    {
        private static readonly string[] Extensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
        private readonly RequestDelegate _next;
        private readonly string _contentRoot;

        public ImageResizeMiddleware(RequestDelegate next, string contentRoot)
        {
            _next = next;
            _contentRoot = contentRoot;
        }

        public async Task Invoke(HttpContext context)
        {
            var widthValue = context.Request.Query["width"].ToString();
            var heightValue = context.Request.Query["height"].ToString();
            if (!int.TryParse(widthValue, out var width) && !int.TryParse(heightValue, out var height))
            {
                await _next(context);
                return;
            }
            int.TryParse(widthValue, out width);
            int.TryParse(heightValue, out height);
            var relative = context.Request.Path.Value?.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
            if (string.IsNullOrEmpty(relative) || Extensions.All(extension => !relative.EndsWith(extension, StringComparison.OrdinalIgnoreCase)))
            {
                await _next(context);
                return;
            }
            var sourcePath = Path.Combine(_contentRoot, relative);
            if (!File.Exists(sourcePath))
            {
                await _next(context);
                return;
            }
            width = Math.Min(width, 2000);
            height = Math.Min(height, 2000);
            var cacheDir = Path.Combine(_contentRoot, "Content", "cache", "images");
            Directory.CreateDirectory(cacheDir);
            var cachePath = Path.Combine(cacheDir, $"{Path.GetFileNameWithoutExtension(sourcePath)}_{width}x{height}{Path.GetExtension(sourcePath)}");
            if (!File.Exists(cachePath))
            {
                using (var image = await Image.LoadAsync(sourcePath))
                {
                    if (width > 0 || height > 0)
                    {
                        image.Mutate(operation => operation.Resize(new ResizeOptions
                        {
                            Size = new Size(width > 0 ? width : 0, height > 0 ? height : 0),
                            Mode = width > 0 && height > 0 ? ResizeMode.Max : ResizeMode.Max
                        }));
                    }
                    await image.SaveAsync(cachePath);
                }
            }
            context.Response.ContentType = "image/" + Path.GetExtension(cachePath).TrimStart('.').Replace("jpg", "jpeg");
            await context.Response.SendFileAsync(cachePath);
        }
    }
}
