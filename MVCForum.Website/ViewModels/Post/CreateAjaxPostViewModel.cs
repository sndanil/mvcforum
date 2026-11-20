namespace MvcForum.Web.ViewModels.Post
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Rendering;
    using Microsoft.AspNetCore.Mvc.Filters;
    using Core.Constants;

    public class CreateAjaxPostViewModel
    {
        [UIHint(Constants.EditorType)]
        [AllowHtml]
        [StringLength(6000)]
        public string PostContent { get; set; }

        public Guid Topic { get; set; }
        public bool DisablePosting { get; set; }
        public Guid? InReplyTo { get; set; }
        public string ReplyToUsername { get; set; }
    }
}