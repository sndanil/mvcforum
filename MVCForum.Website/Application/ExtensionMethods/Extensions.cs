namespace MvcForum.Web.Application.ExtensionMethods
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Web;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Rendering;
    using Microsoft.AspNetCore.Mvc.Filters;
    using Microsoft.AspNetCore.Mvc.Rendering;
    using Microsoft.AspNetCore.Routing;
    using Microsoft.Extensions.DependencyInjection;
    using Core;
    using Core.Interfaces.Services;
    using Core.Ioc;
    using Core.Models.Entities;

    public static class Extensions
    {
        /// <summary>
        ///     Create an action link to an action in the Admin area.
        /// </summary>
        public static IHtmlContent AdminActionLink(this IHtmlHelper htmlHelper, string linkText, string actionName,
            string adminControllerName)
        {
            // http://stackoverflow.com/questions/2036305/how-to-specify-an-area-name-in-an-action-link
            return htmlHelper.ActionLink(linkText, actionName, adminControllerName, new {Area = "Admin"}, new { });
        }

        public static string MemberImage(this MembershipUser user, int size)
        {
            return AppHelpers.MemberImage(user.Avatar, user.Email, user.Id, size);
        }

        /// <summary>
        ///     Gets the site settings
        /// </summary>
        /// <param name="helper"></param>
        /// <returns></returns>
        public static Settings Settings(this IHtmlHelper helper)
        {
            return UnityHelper.Container.Resolve<ISettingsService>().GetSettings();
        }

        public static MembershipUser CurrentMember(this IHtmlHelper helper)
        {
            if (HttpContext.Current.User.Identity.IsAuthenticated)
            {
                return UnityHelper.Container.Resolve<IMembershipService>().GetUser(HttpContext.Current.User.Identity.Name, true);
            }
            return null;
        }

        public static string KiloFormat(this int num)
        {
            if (num >= 1000000)
            {
                return (num / 1000000D).ToString("0.#") + "M";
            }

            if (num >= 10000)
            {
                return (num / 1000D).ToString("#,0K");
            }

            if (num >= 1000)
            {
                return (num / 1000D).ToString("0.#") + "K";
            }

            return num.ToString(CultureInfo.InvariantCulture);
        }

        /// <summary>
        ///     Gets the specific language text from the language key
        /// </summary>
        /// <param name="helper"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        //[Obsolete]
        public static string LanguageString(this IHtmlHelper helper, string key)
        {
            return Lang(helper, key);
        }

        public static string Lang(this IHtmlHelper helper, string key)
        {
            var locService = UnityHelper.Container.Resolve<ILocalizationService>();
            return locService.GetResourceString(key);
        }

        public static IEnumerable<T> Distinct<T, TKey>(this IEnumerable<T> list, Func<T, TKey> lookup)
            where TKey : struct
        {
            return list.Distinct(new StructEqualityComparer<T, TKey>(lookup));
        }


        //     <nav>
        //   <ul class="pagination">
        //     <li class="disabled"><a href="#" aria-label="Previous"><span aria-hidden="true">«</span></a></li>
        //     <li class="active"><a href="#">1 <span class="sr-only">(current)</span></a></li>
        //     <li><a href="#">2</a></li>
        //     <li><a href="#">3</a></li>
        //     <li><a href="#">4</a></li>
        //     <li><a href="#">5</a></li>
        //     <li><a href="#" aria-label="Next"><span aria-hidden="true">»</span></a></li>
        //  </ul>
        //</nav>

        public static IHtmlContent Pager(this IHtmlHelper helper, int currentPage, int pageSize, int totalItemCount,
            object routeValues, string actionOveride = null, string controllerOveride = null)
        {
            // how many pages to display in each page group const  	
            var cGroupSize = ForumConfiguration.Instance.PagingGroupSize;
            var pageCount = (int) Math.Ceiling(totalItemCount / (double) pageSize);

            if (pageCount <= 0)
            {
                return null;
            }

            // cleanup any out bounds page number passed  	
            currentPage = Math.Max(currentPage, 1);
            currentPage = Math.Min(currentPage, pageCount);

            var urlHelper = helper.ViewContext.HttpContext.RequestServices
                .GetRequiredService<Microsoft.AspNetCore.Mvc.Routing.IUrlHelperFactory>()
                .GetUrlHelper(helper.ViewContext);
            var container = new System.Text.StringBuilder();
            container.Append("<ul class=\"pagination\">");
            var actionName = !string.IsNullOrWhiteSpace(actionOveride)
                ? actionOveride
                : helper.ViewContext.RouteData.GetRequiredString("action");
            var controllerName = !string.IsNullOrWhiteSpace(controllerOveride)
                ? controllerOveride
                : helper.ViewContext.RouteData.GetRequiredString("controller");

            // calculate the last page group number starting from the current page  	
            // until we hit the next whole divisible number  	
            var lastGroupNumber = currentPage;
            while (lastGroupNumber % cGroupSize != 0)
            {
                lastGroupNumber++;
            }

            // correct if we went over the number of pages  	
            var groupEnd = Math.Min(lastGroupNumber, pageCount);

            // work out the first page group number, we use the lastGroupNumber instead of  	
            // groupEnd so that we don't include numbers from the previous group if we went  	
            // over the page count  	
            var groupStart = lastGroupNumber - (cGroupSize - 1);

            void Link(string css, string text, int page)
            {
                var routingValues = new RouteValueDictionary(routeValues) { { "p", page } };
                var href = urlHelper.Action(actionName, controllerName, routingValues);
                container.Append("<li class=\"").Append(css).Append("\"><a href=\"")
                    .Append(href).Append("\">").Append(text).Append("</a></li>");
            }

            if (currentPage > 1)
            {
                Link("previous", "\u00ab", currentPage - 1);
            }

            if (currentPage > cGroupSize)
            {
                Link("previous-dots", "...", groupStart - cGroupSize);
            }

            for (var i = groupStart; i <= groupEnd; i++)
            {
                Link(i == currentPage ? "active" : "p", i.ToString(), i);
            }

            if (pageCount > groupEnd)
            {
                Link("next-dots", "...", groupEnd + 1);
            }

            if (currentPage < pageCount)
            {
                Link("next", "\u00bb", currentPage + 1);
            }

            container.Append("</ul>");
            return new Microsoft.AspNetCore.Html.HtmlString("<nav>" + container + "</nav>");
        }
    }

    internal class StructEqualityComparer<T, TKey> : IEqualityComparer<T> where TKey : struct
    {
        private readonly Func<T, TKey> lookup;

        public StructEqualityComparer(Func<T, TKey> lookup)
        {
            this.lookup = lookup;
        }

        public bool Equals(T x, T y)
        {
            return lookup(x).Equals(lookup(y));
        }

        public int GetHashCode(T obj)
        {
            return lookup(obj).GetHashCode();
        }
    }
}
