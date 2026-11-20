namespace MvcForum.Web.Application.CustomActionResults
{
    using System;
    using System.Collections.Generic;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Rendering;
    using Microsoft.AspNetCore.Mvc.Filters;
    using System.Xml;
    using Core.Models.General;

    public class GoogleSitemapResult : ActionResult
    {
        private readonly List<SitemapEntry> _items;

        public GoogleSitemapResult(IEnumerable<SitemapEntry> items)
        {
            _items = new List<SitemapEntry>(items);
        }

        public override async System.Threading.Tasks.Task ExecuteResultAsync(ActionContext context)
        {
            var settings = new XmlWriterSettings {Indent = true, NewLineHandling = NewLineHandling.Entitize, CloseOutput = false};

            context.HttpContext.Response.ContentType = "text/xml";
            using (var _writer = XmlWriter.Create(context.HttpContext.Response.Body, settings))
            {
                var request = context.HttpContext.Request;
                var currentUrl = $"{request.Scheme}://{request.Host}";

                // Begin structure
                _writer.WriteStartElement("urlset", "http://www.sitemaps.org/schemas/sitemap/0.9");

                // Individual items
                _items.ForEach(x =>
                {
                    _writer.WriteStartElement("url");
                    _writer.WriteElementString("loc", string.Concat(currentUrl, x.Url));
                    _writer.WriteElementString("lastmod", string.Concat(x.LastUpdated.ToString("s"), "+00:00"));
                    _writer.WriteElementString("changefreq", x.ChangeFrequency.ToString());
                    _writer.WriteElementString("priority", string.IsNullOrWhiteSpace(x.Priority) ? "0.5" : x.Priority);
                    _writer.WriteEndElement();
                });

                // End structure
                _writer.WriteEndElement();
            }
        }
    }
}