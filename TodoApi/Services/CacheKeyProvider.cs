using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using TodoApi.Models;

namespace TodoApi.Services
{
    public class CacheKeyProvider : ICacheKeyProvider
    {
        private readonly IDistributedCache _cache;
        private readonly CacheSettings _settings;
        private readonly IStampService _stampService;
        private readonly ILogger<CacheKeyProvider> _logger;

        public CacheKeyProvider(IDistributedCache cache, IOptions<CacheSettings> options, IStampService stampService, ILogger<CacheKeyProvider>? logger = null)
        {
            _cache = cache;
            _settings = options.Value;
            _stampService = stampService;
            _logger = logger ?? NullLogger<CacheKeyProvider>.Instance;
        }

        public async Task<string> GetListKeyAsync()
        {
            var stamp = await _stampService.GetStampAsync();
            var key = $"{_settings.Prefix}:{stamp}:{_settings.TodoListKey}";
            _logger.LogDebug("Composed list cache key {Key}", key);
            return key;
        }

        public async Task<string> GetItemKeyAsync(int id)
        {
            var stamp = await _stampService.GetStampAsync();
            var itemKey = string.Format(_settings.TodoItemKeyFormat, id);
            var key = $"{_settings.Prefix}:{stamp}:{itemKey}";
            _logger.LogDebug("Composed item cache key {Key}", key);
            return key;
        }
    }
}
