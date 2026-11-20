namespace MvcForum.Core.ExtensionMethods
{
    using System;
    using System.IO;
    using System.Linq;
    using System.Web;
    using Models.General;
    using Providers.Storage;
    using SixLabors.ImageSharp;
    using SixLabors.ImageSharp.Formats.Jpeg;
    using SixLabors.ImageSharp.Processing;

    public static class ImageExtensions
    {
        public static string ImageToBase64(this Image image)
        {
            using (var memory = new MemoryStream())
            {
                image.Save(memory, new JpegEncoder());
                return Convert.ToBase64String(memory.ToArray());
            }
        }

        public static Image Base64ToImage(this string base64String)
        {
            var imageBytes = Convert.FromBase64String(base64String);
            return Image.Load(imageBytes);
        }

        public static Image ToImage(this HttpPostedFileBase httpPostedFile)
        {
            var source = Image.Load(httpPostedFile.InputStream);
            source.Mutate(img => img.AutoOrient());
            return source;
        }

        public static UploadFileResult Upload(this Image image, string uploadFolderPath, string fileName)
        {
            var upResult = new UploadFileResult { UploadSuccessful = true };
            try
            {
                if (!Directory.Exists(uploadFolderPath))
                {
                    Directory.CreateDirectory(uploadFolderPath);
                }
                if (string.IsNullOrWhiteSpace(fileName))
                {
                    fileName = "I".AppendUniqueIdentifier();
                    fileName = $"{fileName.ToLower()}.jpg";
                }
                using (var stream = new MemoryStream())
                {
                    image.Save(stream, new JpegEncoder());
                    stream.Position = 0;
                    var file = new MemoryFile(stream, "image/jpeg", fileName);
                    upResult.UploadedFileName = fileName;
                    upResult.UploadedFileUrl = StorageProvider.Current.SaveAs(uploadFolderPath, fileName, file);
                }
            }
            catch (Exception ex)
            {
                upResult.UploadSuccessful = false;
                upResult.ErrorMessage = ex.Message;
            }
            return upResult;
        }
    }
}
