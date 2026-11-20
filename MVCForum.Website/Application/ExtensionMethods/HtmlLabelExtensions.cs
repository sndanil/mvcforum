namespace MvcForum.Web.Application.ExtensionMethods
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Linq.Expressions;
    using Microsoft.AspNetCore.Html;
    using Microsoft.AspNetCore.Mvc.ModelBinding;
    using Microsoft.AspNetCore.Mvc.Rendering;
    using Microsoft.AspNetCore.Mvc.ViewFeatures;
    using Microsoft.Extensions.DependencyInjection;

    public static class HtmlLabelExtensions
    {
        public static MvcLabel BeginLabelFor<TModel, TValue>(this IHtmlHelper<TModel> html, Expression<Func<TModel, TValue>> expression)
        {
            return BeginLabelFor(html, expression, null, null);
        }

        public static MvcLabel BeginLabelFor<TModel, TValue>(this IHtmlHelper<TModel> html, Expression<Func<TModel, TValue>> expression, string labelText)
        {
            return BeginLabelFor(html, expression, labelText, null);
        }

        public static MvcLabel BeginLabelFor<TModel, TValue>(this IHtmlHelper<TModel> html, Expression<Func<TModel, TValue>> expression, object htmlAttributes)
        {
            return BeginLabelFor(html, expression, null, htmlAttributes);
        }

        public static MvcLabel BeginLabelFor<TModel, TValue>(this IHtmlHelper<TModel> html, Expression<Func<TModel, TValue>> expression, IDictionary<string, object> htmlAttributes)
        {
            return BeginLabelFor(html, expression, null, htmlAttributes);
        }

        public static MvcLabel BeginLabelFor<TModel, TValue>(this IHtmlHelper<TModel> html, Expression<Func<TModel, TValue>> expression, string labelText, object htmlAttributes)
        {
            return BeginLabelFor(html, expression, labelText, HtmlHelper.AnonymousObjectToHtmlAttributes(htmlAttributes));
        }

        public static MvcLabel BeginLabelFor<TModel, TValue>(this IHtmlHelper<TModel> html, Expression<Func<TModel, TValue>> expression, string labelText, IDictionary<string, object> htmlAttributes)
        {
            var provider = html.ViewContext.HttpContext.RequestServices.GetRequiredService<ModelExpressionProvider>();
            var modelExpression = provider.CreateModelExpression(html.ViewData, expression);
            return LabelHelper(html, modelExpression.Metadata, modelExpression.Name, labelText, htmlAttributes);
        }

        public static MvcLabel BeginLabel(this IHtmlHelper html, string expression)
        {
            return BeginLabel(html, expression, null, null);
        }

        public static MvcLabel BeginLabel(this IHtmlHelper html, string expression, string labelText)
        {
            return BeginLabel(html, expression, labelText, null);
        }

        public static MvcLabel BeginLabel(this IHtmlHelper html, string expression, object htmlAttributes)
        {
            return BeginLabel(html, expression, null, HtmlHelper.AnonymousObjectToHtmlAttributes(htmlAttributes));
        }

        public static MvcLabel BeginLabel(this IHtmlHelper html, string expression, string labelText, object htmlAttributes)
        {
            return BeginLabel(html, expression, labelText, HtmlHelper.AnonymousObjectToHtmlAttributes(htmlAttributes));
        }

        public static MvcLabel BeginLabel(this IHtmlHelper html, string expression, string labelText, IDictionary<string, object> htmlAttributes)
        {
            return LabelHelper(html, html.ViewData.ModelMetadata, expression, labelText, htmlAttributes);
        }

        public static MvcLabel BeginLabelForModel(this IHtmlHelper html)
        {
            return LabelHelper(html, html.ViewData.ModelMetadata, string.Empty, null, null);
        }

        public static MvcLabel BeginLabelForModel(this IHtmlHelper html, string labelText)
        {
            return LabelHelper(html, html.ViewData.ModelMetadata, string.Empty, labelText, null);
        }

        public static MvcLabel BeginLabelForModel(this IHtmlHelper html, object htmlAttributes)
        {
            return LabelHelper(html, html.ViewData.ModelMetadata, string.Empty, null, HtmlHelper.AnonymousObjectToHtmlAttributes(htmlAttributes));
        }

        public static MvcLabel BeginLabelForModel(this IHtmlHelper html, string labelText, object htmlAttributes)
        {
            return LabelHelper(html, html.ViewData.ModelMetadata, string.Empty, labelText, HtmlHelper.AnonymousObjectToHtmlAttributes(htmlAttributes));
        }

        internal static MvcLabel LabelHelper(IHtmlHelper html, ModelMetadata metadata, string htmlFieldName, string labelText = null, IDictionary<string, object> htmlAttributes = null)
        {
            var resolvedLabelText = labelText ?? metadata?.DisplayName ?? metadata?.PropertyName ?? htmlFieldName?.Split('.').Last();
            var fullName = html.ViewContext.ViewData.TemplateInfo.GetFullHtmlFieldName(htmlFieldName ?? string.Empty);
            var id = fullName.Replace(".", "_").Replace("[", "_").Replace("]", "_");
            var tag = new TagBuilder("label");
            tag.Attributes["for"] = id;
            if (htmlAttributes != null)
            {
                tag.MergeAttributes(htmlAttributes, true);
            }
            tag.TagRenderMode = TagRenderMode.StartTag;
            tag.WriteTo(html.ViewContext.Writer, System.Text.Encodings.Web.HtmlEncoder.Default);
            return new MvcLabel(html.ViewContext, resolvedLabelText);
        }

        internal static void EndLabel(ViewContext viewContext, string labelText)
        {
            if (!string.IsNullOrWhiteSpace(labelText))
            {
                viewContext.Writer.Write(labelText);
            }
            viewContext.Writer.Write("</label>");
        }
    }

    public class MvcLabel : IDisposable
    {
        private readonly string _labelText;
        private readonly ViewContext _viewContext;
        private bool _disposed;

        public MvcLabel(ViewContext viewContext, string labelText)
        {
            _viewContext = viewContext ?? throw new ArgumentNullException(nameof(viewContext));
            _labelText = labelText;
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }
            _disposed = true;
            HtmlLabelExtensions.EndLabel(_viewContext, _labelText);
        }
    }
}
