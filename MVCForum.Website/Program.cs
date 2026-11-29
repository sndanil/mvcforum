namespace MvcForum.Web
{
    using System;
    using System.IO;
    using System.Linq;
    using System.Security.Claims;
    using System.Threading;
    using System.Threading.Tasks;
    using System.Web;
    using System.Web.Hosting;
    using System.Web.Security;
    using Application;
    using Core;
    using Core.Data.Context;
    using Core.Interfaces;
    using Core.Interfaces.Services;
    using Core.Ioc;
    using Core.Reflection;
    using Core.Services;
    using Core.Services.Migrations;
    using Hangfire;
    using Hangfire.PostgreSql;
    using Microsoft.AspNetCore.Authentication;
    using Microsoft.AspNetCore.DataProtection;
    using Microsoft.AspNetCore.Authentication.Cookies;
    using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
            using Microsoft.AspNetCore.HttpOverrides;
            using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.FileProviders;
    using Microsoft.Extensions.Hosting;

    public class Program
    {
        public static void Main(string[] args)
        {
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
            var builder = WebApplication.CreateBuilder(args);
            var connectionString = builder.Configuration.GetConnectionString("MVCForumContext");

            builder.Services.AddHttpContextAccessor();
            builder.Services.Configure<ForwardedHeadersOptions>(options =>
            {
                options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto | ForwardedHeaders.XForwardedHost;
            });
            // ключи вне каталога приложения: деплой не должен разлогинивать пользователей
            builder.Services.AddDataProtection()
                .PersistKeysToFileSystem(new DirectoryInfo(
                    builder.Configuration["DataProtection:KeysPath"] ?? "/var/lib/mvcforum/keys"));
            builder.Services.AddMemoryCache();
            builder.Services.AddDistributedMemoryCache();
            builder.Services.AddSession();
            builder.Services.AddRouting(options =>
            {
                options.LowercaseUrls = true;
                options.AppendTrailingSlash = true;
            });
            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.Cookie.Name = FormsAuthentication.FormsCookieName;
                    options.LoginPath = "/members/logon";
                    options.ExpireTimeSpan = TimeSpan.FromMinutes(432000);
                    options.SlidingExpiration = true;
                });
            builder.Services.AddAuthorization();
            builder.Services.AddControllersWithViews(options =>
                {
                    options.ModelBinderProviders.Insert(0, new PostedFileModelBinderProvider());
                    options.Filters.Add<LogExceptionFilter>();
                    options.Filters.Add<JsonTempDataFilter>();
                })
                .AddRazorRuntimeCompilation()
                .AddRazorOptions(options => options.ViewLocationExpanders.Add(new ThemeViewLocationExpander()));

            builder.Services.AddDbContext<MvcForumContext>(options =>
            {
                options.UseLazyLoadingProxies();
                options.UseNpgsql(connectionString);
            });
            builder.Services.AddScoped<IMvcForumContext>(provider => provider.GetRequiredService<MvcForumContext>());
            RegisterServices(builder.Services);
            builder.Services.AddHangfire(config => config.UsePostgreSqlStorage(storage => storage.UseNpgsqlConnection(connectionString)));
            builder.Services.AddHangfireServer();
            builder.Services.AddHostedService<ForumBootstrapHostedService>();

            var app = builder.Build();
            HttpContextBridge.Accessor = app.Services.GetRequiredService<IHttpContextAccessor>();
            UnityHelper.SetRoot(app.Services);
            HostingEnvironment.ApplicationPhysicalPath = app.Environment.ContentRootPath;
            FormsAuthentication.SignInHandler = SignIn;
            FormsAuthentication.SignOutHandler = () =>
            {
                HttpContextBridge.AspNetCore?.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme).GetAwaiter().GetResult();
            };

            app.UseForwardedHeaders();
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler(errorApp =>
                {
                    errorApp.Run(async context =>
                    {
                        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                        context.Response.ContentType = "text/html; charset=utf-8";
                        await context.Response.WriteAsync("<!DOCTYPE html><html><head><meta charset=\"utf-8\"><title>Error</title></head><body><p>Sorry, an error occurred.</p></body></html>");
                    });
                });
            }
            app.UseMiddleware<ImageResizeMiddleware>(app.Environment.ContentRootPath);
            MapStatic(app, "Content", "/content");
            MapStatic(app, "Content", "/Content");
            MapStatic(app, "Scripts", "/scripts");
            MapStatic(app, "Scripts", "/Scripts");
            MapStatic(app, "Themes", "/Themes");
            app.UseStaticFiles();
            app.UseRouting();
            app.UseSession();
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapControllers();
            app.MapForumRoutes();
            app.Run();
        }

        private static void MapStatic(WebApplication app, string folder, string requestPath)
        {
            var path = Path.Combine(app.Environment.ContentRootPath, folder);
            if (!Directory.Exists(path))
            {
                return;
            }
            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(path),
                RequestPath = requestPath
            });
        }

        private static void RegisterServices(IServiceCollection services)
        {
            services.AddScoped<IConfigService, ConfigService>();
            services.AddScoped<ICacheService, CacheService>();
            services.AddScoped<IRoleService, RoleService>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<IMembershipService, MembershipService>();
            services.AddScoped<IPermissionService, PermissionService>();
            services.AddScoped<ISettingsService, SettingsService>();
            services.AddScoped<ITopicService, TopicService>();
            services.AddScoped<ITopicTagService, TopicTagService>();
            services.AddScoped<IPostService, PostService>();
            services.AddScoped<ILocalizationService, LocalizationService>();
            services.AddScoped<IVoteService, VoteService>();
            services.AddScoped<IBadgeService, BadgeService>();
            services.AddScoped<IMembershipUserPointsService, MembershipUserPointsService>();
            services.AddScoped<ICategoryPermissionForRoleService, CategoryPermissionForRoleService>();
            services.AddScoped<IPrivateMessageService, PrivateMessageService>();
            services.AddScoped<ILoggingService, LoggingService>();
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<EmailService>();
            services.AddScoped<IReportService, ReportService>();
            services.AddScoped<IActivityService, ActivityService>();
            services.AddScoped<IPollService, PollService>();
            services.AddScoped<IBannedEmailService, BannedEmailService>();
            services.AddScoped<IBannedWordService, BannedWordService>();
            services.AddScoped<IUploadedFileService, UploadedFileService>();
            services.AddScoped<IFavouriteService, FavouriteService>();
            services.AddScoped<IGlobalPermissionForRoleService, GlobalPermissionForRoleService>();
            services.AddScoped<INotificationService, NotificationService>();
            services.AddScoped<IBlockService, BlockService>();
            services.AddScoped<IPostEditService, PostEditService>();
            services.AddScoped<IAssemblyProvider, AssemblyProvider>();
            services.AddScoped<ISpamService, SpamService>();
            services.AddScoped<Core.Interfaces.UnitOfWork.IUnitOfWorkManager, Core.Data.UnitOfWork.UnitOfWorkManager>();
            services.AddScoped<RecurringJobService>();
        }

        private static void SignIn(string userName, bool persistent)
        {
            var http = HttpContextBridge.AspNetCore;
            if (http == null || string.IsNullOrWhiteSpace(userName))
            {
                return;
            }
            var context = http.RequestServices.GetRequiredService<IMvcForumContext>();
            var user = context.MembershipUser.Include(member => member.Roles).FirstOrDefault(member => member.UserName == userName);
            var claims = new System.Collections.Generic.List<Claim> { new Claim(ClaimTypes.Name, userName) };
            if (user?.Roles != null)
            {
                foreach (var role in user.Roles)
                {
                    claims.Add(new Claim(ClaimTypes.Role, role.RoleName));
                }
            }
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            http.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity), new Microsoft.AspNetCore.Authentication.AuthenticationProperties
            {
                IsPersistent = persistent
            }).GetAwaiter().GetResult();
        }
    }

    public class ForumBootstrapHostedService : IHostedService
    {
        private readonly IServiceProvider _services;

        public ForumBootstrapHostedService(IServiceProvider services)
        {
            _services = services;
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            using (var scope = _services.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<MvcForumContext>();
                context.Database.Migrate();
                new ForumSeedService().Seed(context);
                var logging = scope.ServiceProvider.GetRequiredService<ILoggingService>();
                logging.Initialise(Math.Max(ForumConfiguration.Instance.LogFileMaxSizeBytes, 100000));
                logging.Error("START APP");
                var assemblies = scope.ServiceProvider.GetRequiredService<IAssemblyProvider>()
                    .GetAssemblies(ForumConfiguration.Instance.PluginSearchLocations).ToList();
                ImplementationManager.SetAssemblies(assemblies);
                try
                {
                    scope.ServiceProvider.GetRequiredService<IBadgeService>().SyncBadges(assemblies);
                    context.SaveChanges();
                }
                catch (Exception ex)
                {
                    logging.Error($"Error processing badge classes: {ex.Message}");
                }
                Core.Events.EventManager.Instance.Initialize(logging, assemblies);
            }
            RecurringJob.AddOrUpdate<RecurringJobService>(job => job.SendMarkAsSolutionReminders(), Cron.HourInterval(6));
            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }
}
