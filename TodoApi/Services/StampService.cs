using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using TodoApi.Models;

namespace TodoApi.Services
{
    public interface IStampService
    {
        Task<string> GetStampAsync();
        Task BumpStampAsync();
    }

    public class StampService : IStampService
    {
        private readonly IDistributedCache _cache;
        private readonly CacheSettings _settings;
        private readonly ILogger<StampService> _logger;

        public StampService(IDistributedCache cache, IOptions<CacheSettings> options, ILogger<StampService>? logger = null)
        {
            _cache = cache;
            _settings = options.Value;
            _logger = logger ?? NullLogger<StampService>.Instance;
        }

        public async Task<string> GetStampAsync()
        {
            var key = _settings.StampKey;
            var stamped = await _cache.GetStringAsync(key);
            if (!string.IsNullOrEmpty(stamped))
            {
                _logger.LogDebug("Using existing stamp {StampKey}={Stamp}", key, stamped);
                return stamped;
            }

            var initial = Guid.NewGuid().ToString("N");
            await _cache.SetStringAsync(key, initial);
            _logger.LogInformation("Initialized stamp {StampKey}={Stamp}", key, initial);
            return initial;
        }

        public async Task BumpStampAsync()
        {
            var key = _settings.StampKey;
            var value = Guid.NewGuid().ToString("N");
            await _cache.SetStringAsync(key, value);
            _logger.LogInformation("Bumped stamp {StampKey} to {Stamp}", key, value);
        }
    }
}
