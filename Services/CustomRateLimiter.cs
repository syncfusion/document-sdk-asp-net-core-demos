using Microsoft.Extensions.Caching.Memory;
using System.Collections.Concurrent;

namespace EJ2CoreSampleBrowser.Services
{
    /// <summary>
    /// Thread-safe in-memory rate limiter that tracks requests per key using a fixed time window or sliding window counter.
    /// </summary>
    public sealed class CustomRateLimiter
    {
        private readonly IMemoryCache _cache;
        private readonly TimeSpan _defaultWindow;
        private readonly int _defaultLimit;
        private readonly ConcurrentDictionary<string, object> _keyLocks = new();

        public CustomRateLimiter(IMemoryCache cache) : this(cache, TimeSpan.FromMinutes(1), 10)
        {
        }

        public CustomRateLimiter(IMemoryCache cache, TimeSpan window, int limit)
        {
            _cache = cache;
            _defaultWindow = window;
            _defaultLimit = limit;
        }

        /// <summary>
        /// Attempts to acquire a rate limit permit for the specified key using the default limit and window.
        /// </summary>
        public bool TryAcquire(string rateLimitKey)
        {
            return TryAcquire(rateLimitKey, _defaultLimit, _defaultWindow);
        }

        /// <summary>
        /// Attempts to acquire a rate limit permit for the specified key with custom limit and window.
        /// </summary>
        public bool TryAcquire(string rateLimitKey, int limit, TimeSpan window)
        {
            var lockObj = _keyLocks.GetOrAdd(rateLimitKey, _ => new object());

            lock (lockObj)
            {
                DateTimeOffset now = DateTimeOffset.UtcNow;

                if (!_cache.TryGetValue(rateLimitKey, out RateLimitState? state) || state is null || now >= state.WindowEnd)
                {
                    state = new RateLimitState
                    {
                        Count = 1,
                        WindowStart = now,
                        WindowEnd = now.Add(window)
                    };

                    _cache.Set(rateLimitKey, state, new MemoryCacheEntryOptions
                    {
                        AbsoluteExpiration = state.WindowEnd,
                        Priority = CacheItemPriority.Normal
                    });

                    return true;
                }

                if (state.Count >= limit)
                {
                    return false;
                }

                state.Count++;

                _cache.Set(rateLimitKey, state, new MemoryCacheEntryOptions
                {
                    AbsoluteExpiration = state.WindowEnd,
                    Priority = CacheItemPriority.Normal
                });

                return true;
            }
        }

        private sealed class RateLimitState
        {
            public int Count { get; set; }
            public DateTimeOffset WindowStart { get; set; }
            public DateTimeOffset WindowEnd { get; set; }
        }
    }
}
