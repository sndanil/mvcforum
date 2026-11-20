namespace MvcForum.Web.ViewModels.PrivateMessage
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Rendering;
    using Microsoft.AspNetCore.Mvc.Filters;
    using Application;
    using Core.Constants;

    public class CreatePrivateMessageViewModel
    {
        [UIHint(Constants.EditorType)]
        [AllowHtml]
        public string Message { get; set; }

        [ForumMvcResourceDisplayName("PM.RecipientUsername")]
        [Required]
        public Guid To { get; set; }
    }
}