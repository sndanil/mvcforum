using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Security.Principal;
using System.Threading;
using Microsoft.AspNetCore.Http;

namespace System.Web
{
    public abstract class HttpPostedFileBase
    {
        public abstract int ContentLength { get; }
        public abstract string ContentType { get; }
        public abstract string FileName { get; }
        public abstract Stream InputStream { get; }
        public abstract void SaveAs(string filename);
    }

    public class HttpPostedFileWrapper : HttpPostedFileBase
    {
        private readonly HttpPostedFileBase _inner;

        public HttpPostedFileWrapper(HttpPostedFileBase inner)
        {
            _inner = inner;
        }

        public override int ContentLength => _inner?.ContentLength ?? 0;
        public override string ContentType => _inner?.ContentType;
        public override string FileName => _inner?.FileName;
        public override Stream InputStream => _inner?.InputStream;
        public override void SaveAs(string filename) => _inner?.SaveAs(filename);
    }

    public class FormFileAdapter : HttpPostedFileBase
    {
        private readonly MemoryStream _buffer;

        public FormFileAdapter(IFormFile file)
        {
            ContentType = file?.ContentType ?? string.Empty;
            FileName = file?.FileName ?? string.Empty;
            _buffer = new MemoryStream();
            if (file != null)
            {
                using (var source = file.OpenReadStream())
                {
                    source.CopyTo(_buffer);
                }
                _buffer.Position = 0;
            }
        }

        public override int ContentLength => (int)_buffer.Length;
        public override string ContentType { get; }
        public override string FileName { get; }
        public override Stream InputStream
        {
            get
            {
                _buffer.Position = 0;
                return _buffer;
            }
        }

        public override void SaveAs(string filename)
        {
            _buffer.Position = 0;
            using (var file = File.Create(filename))
            {
                _buffer.CopyTo(file);
            }
        }
    }

    public class HttpCookie
    {
        public HttpCookie(string name)
        {
            Name = name;
        }

        public string Name { get; }
        public string Value { get; set; }
        public DateTime Expires { get; set; }
        public bool HttpOnly { get; set; }
    }

    public class HttpFileCollection
    {
        private readonly IFormFileCollection _files;

        public HttpFileCollection(IFormFileCollection files)
        {
            _files = files;
        }

        public string[] AllKeys => _files?.Select(f => f.Name).Distinct().ToArray() ?? Array.Empty<string>();

        public HttpPostedFileBase this[string name]
        {
            get
            {
                var file = _files?.GetFile(name);
                return file == null ? null : new FormFileAdapter(file);
            }
        }

        public HttpPostedFileBase this[int index]
        {
            get
            {
                if (_files == null || index < 0 || index >= _files.Count)
                {
                    return null;
                }
                return new FormFileAdapter(_files[index]);
            }
        }
    }

    public class HttpCookieCollection
    {
        private readonly HttpRequest _request;
        private readonly HttpResponse _response;

        public HttpCookieCollection(HttpRequest request, HttpResponse response)
        {
            _request = request;
            _response = response;
        }

        public HttpCookie this[string name]
        {
            get
            {
                if (_request != null && _request.Cookies.TryGetValue(name, out var value))
                {
                    return new HttpCookie(name) { Value = value };
                }
                return null;
            }
        }

        public void Add(HttpCookie cookie)
        {
            if (cookie == null || _response == null)
            {
                return;
            }
            var options = new CookieOptions();
            if (cookie.Expires != default)
            {
                options.Expires = new DateTimeOffset(DateTime.SpecifyKind(cookie.Expires, DateTimeKind.Utc));
            }
            _response.Cookies.Append(cookie.Name, cookie.Value ?? string.Empty, options);
        }
    }

    public class HttpServerUtility
    {
        public string MapPath(string path) => Hosting.HostingEnvironment.MapPath(path);
    }

    public class ItemsDictionary
    {
        private readonly IDictionary<object, object> _items;

        public ItemsDictionary(IDictionary<object, object> items)
        {
            _items = items ?? new Dictionary<object, object>();
        }

        public bool Contains(object key) => _items.ContainsKey(key);

        public void Add(object key, object value) => _items[key] = value;

        public object this[object key]
        {
            get => _items.ContainsKey(key) ? _items[key] : null;
            set => _items[key] = value;
        }
    }

    public class ObjectSession
    {
        private readonly Dictionary<string, object> _bag;

        private ObjectSession(Dictionary<string, object> bag)
        {
            _bag = bag;
        }

        public static ObjectSession For(Microsoft.AspNetCore.Http.HttpContext http)
        {
            if (http == null)
            {
                return new ObjectSession(new Dictionary<string, object>());
            }
            const string key = "__mvcforum_object_session";
            if (!(http.Items[key] is Dictionary<string, object> bag))
            {
                bag = new Dictionary<string, object>(StringComparer.Ordinal);
                http.Items[key] = bag;
            }
            return new ObjectSession(bag);
        }

        public object this[string key]
        {
            get => _bag.TryGetValue(key, out var value) ? value : null;
            set => _bag[key] = value;
        }

        public void Abandon() => _bag.Clear();

        public void Remove(string key) => _bag.Remove(key);
    }

    public sealed class QueryStringCollection
    {
        private readonly HttpRequest _request;

        public QueryStringCollection(HttpRequest request)
        {
            _request = request;
        }

        public string this[string key] => _request == null ? null : _request.Query[key].ToString();
    }

    public sealed class HeaderLookup
    {
        private readonly HttpRequest _request;

        public HeaderLookup(HttpRequest request)
        {
            _request = request;
        }

        public string this[string key]
        {
            get
            {
                if (_request == null || !_request.Headers.TryGetValue(key, out var values) || values.Count == 0)
                {
                    return null;
                }
                return values.ToString();
            }
        }
    }

    public class LegacyHttpRequest
    {
        private readonly HttpRequest _request;

        public LegacyHttpRequest(HttpRequest request)
        {
            _request = request;
            IFormFileCollection files = null;
            if (request != null && request.HasFormContentType)
            {
                files = request.Form?.Files;
            }
            Files = new HttpFileCollection(files);
            Cookies = new HttpCookieCollection(request, null);
            ServerVariables = new ServerVariableCollection(request);
            QueryString = new QueryStringCollection(request);
        }

        public HttpFileCollection Files { get; }
        public HttpCookieCollection Cookies { get; }
        public ServerVariableCollection ServerVariables { get; }
        public QueryStringCollection QueryString { get; }
        public HeaderLookup Headers => new HeaderLookup(_request);
        public string UserAgent => _request?.Headers.UserAgent.ToString();

        public Uri Url
        {
            get
            {
                if (_request == null)
                {
                    return new Uri("http://localhost/");
                }
                return new Uri($"{_request.Scheme}://{_request.Host}{_request.PathBase}{_request.Path}{_request.QueryString}");
            }
        }

        public string this[string key]
        {
            get
            {
                if (_request == null)
                {
                    return null;
                }
                if (_request.Query.TryGetValue(key, out var query) && query.Count > 0)
                {
                    return query.ToString();
                }
                if (_request.HasFormContentType && _request.Form.TryGetValue(key, out var form) && form.Count > 0)
                {
                    return form.ToString();
                }
                return null;
            }
        }

        public bool IsAjaxRequest() =>
            string.Equals(_request?.Headers["X-Requested-With"], "XMLHttpRequest", StringComparison.OrdinalIgnoreCase);
    }

    public class ServerVariableCollection
    {
        private readonly HttpRequest _request;

        public ServerVariableCollection(HttpRequest request)
        {
            _request = request;
        }

        public string this[string name]
        {
            get
            {
                if (_request == null || string.IsNullOrEmpty(name))
                {
                    return null;
                }
                switch (name.ToUpperInvariant())
                {
                    case "HTTP_USER_AGENT":
                        return _request.Headers.UserAgent.ToString();
                    case "HTTP_REFERER":
                        return _request.Headers.Referer.ToString();
                    case "REMOTE_ADDR":
                        return _request.HttpContext.Connection.RemoteIpAddress?.ToString();
                    case "SERVER_NAME":
                    case "HTTP_HOST":
                        return _request.Host.Host;
                    case "HTTP_X_FORWARDED_FOR":
                        return _request.Headers["X-Forwarded-For"].ToString();
                    default:
                        return null;
                }
            }
        }
    }

    public class LegacyHttpResponse
    {
        private readonly HttpResponse _response;

        public LegacyHttpResponse(HttpResponse response)
        {
            _response = response;
            Cookies = new HttpCookieCollection(null, response);
        }

        public HttpCookieCollection Cookies { get; }

        public void Redirect(string url)
        {
            _response.Redirect(url);
        }
    }

    public class HttpContext
    {
        private readonly Microsoft.AspNetCore.Http.HttpContext _http;

        private HttpContext(Microsoft.AspNetCore.Http.HttpContext http)
        {
            _http = http;
            Request = new LegacyHttpRequest(http?.Request);
            Response = new LegacyHttpResponse(http?.Response);
            Items = new ItemsDictionary(http?.Items);
            Server = new HttpServerUtility();
            Session = ObjectSession.For(http);
        }

        public static HttpContext Current
        {
            get
            {
                var http = HttpContextBridge.AspNetCore;
                return http == null ? null : new HttpContext(http);
            }
        }

        public LegacyHttpRequest Request { get; }
        public LegacyHttpResponse Response { get; }
        public ItemsDictionary Items { get; }
        public HttpServerUtility Server { get; }
        public ObjectSession Session { get; }

        public IPrincipal User
        {
            get => _http?.User;
            set
            {
                if (_http != null && value is ClaimsPrincipal claims)
                {
                    _http.User = claims;
                }
            }
        }
    }

    public class HttpContextBase
    {
        public LegacyHttpRequest Request { get; set; }
    }

    public static class VirtualPathUtility
    {
        public static string ToAbsolute(string virtualPath)
        {
            if (string.IsNullOrEmpty(virtualPath))
            {
                return "/";
            }
            if (virtualPath.StartsWith("~/"))
            {
                return virtualPath.Substring(1);
            }
            return virtualPath;
        }

        public static string GetExtension(string virtualPath)
        {
            if (string.IsNullOrEmpty(virtualPath))
            {
                return null;
            }
            var query = virtualPath.IndexOf('?');
            if (query >= 0)
            {
                virtualPath = virtualPath.Substring(0, query);
            }
            var slash = virtualPath.LastIndexOf('/');
            var dot = virtualPath.LastIndexOf('.');
            if (dot < 0 || dot < slash)
            {
                return null;
            }
            return virtualPath.Substring(dot);
        }
    }

    public static class HttpContextBridge
    {
        public static IHttpContextAccessor Accessor { get; set; }

        public static Microsoft.AspNetCore.Http.HttpContext AspNetCore => Accessor?.HttpContext;
    }
}

namespace System.Web.Hosting
{
    public static class HostingEnvironment
    {
        public static string ApplicationPhysicalPath { get; set; } = AppContext.BaseDirectory;

        public static string MapPath(string virtualPath)
        {
            var root = ApplicationPhysicalPath ?? AppContext.BaseDirectory;
            if (string.IsNullOrWhiteSpace(virtualPath) || virtualPath == "~" || virtualPath == "~/")
            {
                return root;
            }
            var relative = virtualPath.Replace('\\', '/');
            if (relative.StartsWith("~/"))
            {
                relative = relative.Substring(2);
            }
            else if (relative.StartsWith("/"))
            {
                relative = relative.Substring(1);
            }
            relative = relative.Replace('/', Path.DirectorySeparatorChar);
            return Path.Combine(root, relative);
        }
    }
}

namespace System.Web.Security
{
    public static class Membership
    {
        public static int MinRequiredPasswordLength { get; set; } = 6;
        public static int MaxInvalidPasswordAttempts { get; set; } = 50;
    }

    public class FormsAuthenticationTicket
    {
        public int Version { get; set; }
        public string Name { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime Expiration { get; set; }
        public bool IsPersistent { get; set; }
        public string UserData { get; set; } = string.Empty;

        public FormsAuthenticationTicket()
        {
        }

        public FormsAuthenticationTicket(int version, string name, DateTime issueDate, DateTime expiration, bool isPersistent, string userData)
        {
            Version = version;
            Name = name;
            IssueDate = issueDate;
            Expiration = expiration;
            IsPersistent = isPersistent;
            UserData = userData ?? string.Empty;
        }
    }

    public class FormsIdentity : IIdentity
    {
        public FormsIdentity(FormsAuthenticationTicket ticket)
        {
            Name = ticket?.Name;
            Ticket = ticket;
        }

        public FormsAuthenticationTicket Ticket { get; }
        public string AuthenticationType => "Forms";
        public bool IsAuthenticated => true;
        public string Name { get; }
    }

    public static class FormsAuthentication
    {
        public const string FormsCookieName = "MvcForumAuth";
        public static Action<string, bool> SignInHandler { get; set; }
        public static Action SignOutHandler { get; set; }

        public static void SetAuthCookie(string userName, bool createPersistentCookie)
        {
            SignInHandler?.Invoke(userName, createPersistentCookie);
        }

        public static void SignOut()
        {
            SignOutHandler?.Invoke();
        }

        public static FormsAuthenticationTicket Decrypt(string encryptedTicket)
        {
            var name = System.Web.HttpContext.Current?.User?.Identity?.Name ?? string.Empty;
            return new FormsAuthenticationTicket
            {
                Version = 1,
                Name = name,
                IssueDate = DateTime.UtcNow,
                Expiration = DateTime.UtcNow.AddDays(7),
                IsPersistent = false,
                UserData = string.Empty
            };
        }
    }
}

namespace System.Data.SqlTypes
{
    public static class SqlDateTime
    {
        public static readonly DateTime MinValue = new DateTime(1753, 1, 1);
    }
}

namespace Microsoft.AspNetCore.Mvc
{
    using System;

    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Class | AttributeTargets.Method)]
    public class AllowHtmlAttribute : Attribute
    {
    }

    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class ChildActionOnlyAttribute : Attribute
    {
    }

    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class ValidateInputAttribute : Attribute
    {
        public ValidateInputAttribute(bool enableValidation)
        {
        }
    }
}

namespace System.Configuration
{
    using System.Collections.Specialized;

    public static class ConfigurationManager
    {
        public static NameValueCollection AppSettings { get; } = new NameValueCollection();
    }
}

namespace Microsoft.Security.Application
{
    public static class Encoder
    {
        public static string UrlEncode(string input) => System.Uri.EscapeDataString(input ?? string.Empty);
    }

    public static class Sanitizer
    {
        private static readonly Ganss.Xss.HtmlSanitizer Html = CreateSanitizer();

        /// <summary>
        /// Классы, которые разрешено сохранять в сообщениях: подсветка кода (language-*),
        /// спойлер, нумерация строк и авто-сворачивание кода.
        /// </summary>
        private static readonly string[] AllowedClassPrefixes = { "language-", "spoiler", "line-numbers", "code-fold", "callout", "postvideo" };

        private static Ganss.Xss.HtmlSanitizer CreateSanitizer()
        {
            var sanitizer = new Ganss.Xss.HtmlSanitizer();

            // Блоки кода, спойлеры и таблицы
            foreach (var tag in new[] { "pre", "code", "kbd", "samp", "details", "summary", "aside", "video", "source", "table", "thead", "tbody", "tfoot", "tr", "th", "td" })
            {
                sanitizer.AllowedTags.Add(tag);
            }

            foreach (var attribute in new[] { "class", "open", "colspan", "rowspan", "controls", "preload", "poster", "playsinline", "width", "height", "muted", "loop" })
            {
                sanitizer.AllowedAttributes.Add(attribute);
            }

            // Оставляем только классы, которые использует форум
            sanitizer.PostProcessNode += (sender, args) =>
            {
                if (args.Node is not AngleSharp.Dom.IElement element || !element.HasAttribute("class"))
                {
                    return;
                }

                var classes = element.GetAttribute("class")
                    .Split(new[] { ' ', '\t', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                    .Where(name => AllowedClassPrefixes.Any(prefix =>
                        name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)))
                    .ToArray();

                if (classes.Length == 0)
                {
                    element.RemoveAttribute("class");
                }
                else
                {
                    element.SetAttribute("class", string.Join(" ", classes));
                }
            };

            return sanitizer;
        }

        public static string GetSafeHtmlFragment(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return input ?? string.Empty;
            }
            return Html.Sanitize(input);
        }
    }
}
