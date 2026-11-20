namespace MvcForum.Web.Application.CustomActionResults
{
    using System;
    using System.Collections.Generic;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Rendering;
    using Microsoft.AspNetCore.Mvc.Filters;
    using System.Xml;
    using Core.Models.General;

    public class RssResult : ActionResult
    {
        private readonly string _description;

        private readonly List<RssItem> _items;
        private readonly string _title;

        /// <summary>
        ///     Initialises the RssResult
        /// </summary>
        /// <param name="items">The items to be added to the rss feed.</param>
        /// <param name="title">The title of the rss feed.</param>
        /// <param name="description">A short description about the rss feed.</param>
        public RssResult(IEnumerable<RssItem> items, string title, string description)
        {
            _items = new List<RssItem>(items);
            _title = title;
            _description = description;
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
                _writer.WriteStartElement("rss");
                _writer.WriteAttributeString("version", "2.0");
                _writer.WriteStartElement("channel");

                _writer.WriteElementString("title", _title);
                _writer.WriteElementString("description", _description);
                _writer.WriteElementString("link", currentUrl);

                // Individual items
                _items.ForEach(x =>
                {
                    _writer.WriteStartElement("item");
                    _writer.WriteElementString("title", x.Title);
                    _writer.WriteElementString("description", x.Description);
                    _writer.WriteElementString("pubDate", x.PublishedDate.ToString("o"));
                    _writer.WriteElementString("link", string.Concat(currentUrl, x.Link));
                    if (!string.IsNullOrWhiteSpace(x.RssImage))
                    {
                        _writer.WriteStartElement("image");
                        _writer.WriteElementString("url", string.Concat(currentUrl, x.RssImage));
                        _writer.WriteElementString("title", x.Title);
                        _writer.WriteElementString("link", string.Concat(currentUrl, x.Link));
                        _writer.WriteEndElement();
                    }
                    _writer.WriteEndElement();
                });

                // End structure
                _writer.WriteEndElement();
                _writer.WriteEndElement();
            }
        }
    }
}