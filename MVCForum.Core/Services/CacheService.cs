namespace MvcForum.Core.Services
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Interfaces.Services;
    using Microsoft.Extensions.Caching.Memory;
    using Models.Enums;

    public partial class CacheService : ICacheService
    {
        private static readonly MemoryCache Cache = new MemoryCache(new MemoryCacheOptions());
        private static readonly List<string> Keys = new List<string>();
        private static readonly object Gate = new object();

        public T Get<T>(string key)
        {
            if (Cache.TryGetValue(key, out var objectToReturn) && objectToReturn != null)
            {
                if (objectToReturn is T typed)
                {
                    return typed;
                }
                try
                {
                    return (T)Convert.ChangeType(objectToReturn, typeof(T));
                }
                catch (InvalidCastException)
                {
                    return default(T);
                }
            }
            return default(T);
        }

        public void Set(string key, object data, CacheTimes minutesToCache)
        {
            if (data == null)
            {
                return;
            }
            Cache.Set(key, data, TimeSpan.FromMinutes((int)minutesToCache));
            lock (Gate)
            {
                if (!Keys.Contains(key))
                {
                    Keys.Add(key);
                }
            }
        }

        public bool IsSet(string key) => Cache.TryGetValue(key, out _);

        public void Invalidate(string key)
        {
            Cache.Remove(key);
            lock (Gate)
            {
                Keys.Remove(key);
            }
        }

        public void Clear()
        {
            List<string> snapshot;
            lock (Gate)
            {
                snapshot = Keys.ToList();
                Keys.Clear();
            }
            foreach (var key in snapshot)
            {
                Cache.Remove(key);
            }
        }

        public void ClearStartsWith(string keyStartsWith)
        {
            if (!string.IsNullOrEmpty(keyStartsWith))
            {
                ClearStartsWith(new List<string> { keyStartsWith });
            }
        }

        public void ClearStartsWith(List<string> keysStartsWith)
        {
            if (keysStartsWith == null)
            {
                return;
            }
            List<string> snapshot;
            lock (Gate)
            {
                snapshot = Keys.ToList();
            }
            foreach (var key in snapshot.Where(key => keysStartsWith.Any(prefix => key.StartsWith(prefix))))
            {
                Invalidate(key);
            }
        }

        public T CachePerRequest<T>(string cacheKey, Func<T> getCacheItem)
        {
            var http = System.Web.HttpContext.Current;
            if (http != null)
            {
                if (!http.Items.Contains(cacheKey))
                {
                    var result = getCacheItem();
                    if (result != null)
                    {
                        SetPerRequest(cacheKey, result);
                        return result;
                    }
                    return default(T);
                }
                return (T)http.Items[cacheKey];
            }
            return getCacheItem();
        }

        public void SetPerRequest(string cacheKey, object objectToCache)
        {
            var http = System.Web.HttpContext.Current;
            if (http != null)
            {
                http.Items.Add(cacheKey, objectToCache);
            }
        }
    }
}
