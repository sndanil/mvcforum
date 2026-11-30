namespace MvcForum.Web.Application.Helpers
{
    using System.Collections.Generic;
    using System.Text;
    using System.Text.RegularExpressions;

    /// <summary>
    /// Подсветка найденных слов в результатах поиска.
    /// Разметка не ломается: замены делаются только в текстовых узлах, теги пропускаются.
    /// </summary>
    public static class HighlightHelper
    {
        private static readonly Regex TagRegex = new Regex("<[^>]+>", RegexOptions.Compiled);

        public static string Html(string html, IEnumerable<string> terms)
        {
            if (string.IsNullOrEmpty(html))
            {
                return html;
            }

            var words = CleanTerms(terms);
            if (words.Count == 0)
            {
                return html;
            }

            // режем на текст и теги, подсвечиваем только текст
            var parts = TagRegex.Split(html);
            var tags = TagRegex.Matches(html);

            var builder = new StringBuilder(html.Length + words.Count * 16);
            for (var i = 0; i < parts.Length; i++)
            {
                builder.Append(HighlightText(parts[i], words));
                if (i < tags.Count)
                {
                    builder.Append(tags[i].Value);
                }
            }

            return builder.ToString();
        }

        public static string Text(string text, IEnumerable<string> terms)
        {
            if (string.IsNullOrEmpty(text))
            {
                return text;
            }

            var words = CleanTerms(terms);
            return words.Count == 0 ? text : HighlightText(text, words);
        }

        private static List<string> CleanTerms(IEnumerable<string> terms)
        {
            var result = new List<string>();
            if (terms == null)
            {
                return result;
            }

            foreach (var term in terms)
            {
                if (string.IsNullOrWhiteSpace(term))
                {
                    continue;
                }

                foreach (var word in term.Split(' '))
                {
                    var trimmed = word.Trim();
                    if (trimmed.Length > 1 && !result.Contains(trimmed))
                    {
                        result.Add(trimmed);
                    }
                }
            }

            return result;
        }

        private static string HighlightText(string text, List<string> words)
        {
            if (string.IsNullOrEmpty(text))
            {
                return text;
            }

            foreach (var word in words)
            {
                text = Regex.Replace(
                    text,
                    Regex.Escape(word),
                    match => "<mark>" + match.Value + "</mark>",
                    RegexOptions.IgnoreCase);
            }

            return text;
        }
    }
}
