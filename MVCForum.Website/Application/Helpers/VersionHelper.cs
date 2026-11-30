namespace MvcForum.Web.Application.Helpers
{
    using System.Net;
    using System.Text.RegularExpressions;

    /// <summary>
    /// Ищет номер версии продукта в тексте сообщения (например, «2.0.261125»).
    /// </summary>
    public static class VersionHelper
    {
        private static readonly Regex TagsRegex = new Regex("<[^>]+>", RegexOptions.Compiled);
        private static readonly Regex VersionRegex = new Regex(@"\b\d+\.\d+\.\d{4,6}\b", RegexOptions.Compiled);

        /// <summary>
        /// Возвращает первую найденную версию или null.
        /// </summary>
        public static string FindVersion(string html)
        {
            if (string.IsNullOrWhiteSpace(html))
            {
                return null;
            }

            var text = WebUtility.HtmlDecode(TagsRegex.Replace(html, " "));
            var match = VersionRegex.Match(text);
            return match.Success ? match.Value : null;
        }
    }
}
