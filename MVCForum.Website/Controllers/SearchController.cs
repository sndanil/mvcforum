namespace MvcForum.Web.Controllers
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.AspNetCore.Mvc.Rendering;
    using Microsoft.AspNetCore.Mvc.Filters;
    using Core;
    using Core.ExtensionMethods;
    using Core.Interfaces;
    using Core.Interfaces.Services;
    using ViewModels.Mapping;
    using ViewModels.Search;

    public partial class SearchController : BaseController
    {
        private readonly ICategoryService _categoryService;
        private readonly IFavouriteService _favouriteService;
        private readonly IPostService _postService;
        private readonly IVoteService _voteService;

        public SearchController(ILoggingService loggingService, IMembershipService membershipService,
            ILocalizationService localizationService, IRoleService roleService, ISettingsService settingsService,
            IPostService postService, IVoteService voteService, IFavouriteService favouriteService,
            ICategoryService categoryService, ICacheService cacheService, IMvcForumContext context)
            : base(loggingService, membershipService, localizationService, roleService,
                settingsService, cacheService, context)
        {
            _postService = postService;
            _voteService = voteService;
            _favouriteService = favouriteService;
            _categoryService = categoryService;
        }

        [HttpGet]
        public virtual async Task<ActionResult> Index(int? p, string term)
        {
            if (!string.IsNullOrWhiteSpace(term))
            {
                if (!string.IsNullOrWhiteSpace(term))
                {
                    term = term.Trim();
                }

                var loggedOnReadOnlyUser = User.GetMembershipUser(MembershipService);
                var loggedOnUsersRole = loggedOnReadOnlyUser.GetRole(RoleService);

                // Get the global settings
                var settings = SettingsService.GetSettings();

                // Get allowed categories
                var allowedCategories = _categoryService.GetAllowedCategories(loggedOnUsersRole);


                // Set the page index
                var pageIndex = p ?? 1;

                // Get all the topics based on the search value
                var posts = await _postService.SearchPosts(pageIndex,
                    ForumConfiguration.Instance.SearchListSize,
                    int.MaxValue,
                    term,
                    allowedCategories);

                // Get all the permissions for these topics
                var topicPermissions =
                    ViewModelMapping.GetPermissionsForTopics(posts.Select(x => x.Topic), RoleService,
                        loggedOnUsersRole);

                // Get the post Ids
                var postIds = posts.Select(x => x.Id).ToList();

                // Get all votes for these posts
                var votes = _voteService.GetVotesByPosts(postIds);

                // Get all favourites for these posts
                var favs = _favouriteService.GetAllPostFavourites(postIds);

                // Create the post view models
                var viewModels = ViewModelMapping.CreatePostViewModels(posts.ToList(), votes, topicPermissions,
                    loggedOnReadOnlyUser, settings, favs);

                // слова запроса — для подсветки в результатах
                ViewBag.SearchTerms = term.Split(' ', System.StringSplitOptions.RemoveEmptyEntries);

                // create the view model
                var viewModel = new SearchViewModel
                {
                    Posts = viewModels,
                    PageIndex = pageIndex,
                    TotalCount = posts.TotalCount,
                    TotalPages = posts.TotalPages,
                    Term = term
                };

                // если ничего не нашлось — подсказываем похожие темы и теги (pg_trgm)
                if (posts.TotalCount == 0 && term.Length >= 3)
                {
                    viewModel.Suggestions = GetSearchSuggestions(term);
                }

                return View(viewModel);
            }

            return RedirectToAction("Index", "Home");
        }


        private List<string> GetSearchSuggestions(string term)
        {
            // similarity() из pg_trgm: ловит опечатки и близкие написания
            const string sql =
                "select \"Value\" from (" +
                "  select distinct \"Name\"::text as \"Value\", similarity(\"Name\"::text, {0}) as score from \"Topic\"" +
                "  union all" +
                "  select distinct \"Tag\"::text as \"Value\", similarity(\"Tag\"::text, {0}) as score from \"TopicTag\"" +
                ") s where s.score > 0.25 order by s.score desc limit 5";

            try
            {
                return ((MvcForum.Core.Data.Context.MvcForumContext)Context).Database
                    .SqlQueryRaw<string>(sql, term)
                    .ToList();
            }
            catch
            {
                return new List<string>();
            }
        }

        [ChildActionOnly]
        public virtual PartialViewResult SideSearch()
        {
            return PartialView();
        }
    }
}