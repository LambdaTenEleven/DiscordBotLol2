using DiscordBot.Common.Configuration;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

namespace DiscordBot.Integrations.Riot.StaticData;

public sealed class DataDragonVersionProvider : IDataDragonVersionProvider
{
    private const string CacheKey = "ddragon_latest_version";

    private readonly IMemoryCache _cache;
    private readonly IDataDragonApi _api;
    private readonly RiotOptions _options;

    public DataDragonVersionProvider(
        IMemoryCache cache,
        IDataDragonApi api,
        IOptions<RiotOptions> options)
    {
        _cache = cache;
        _api = api;
        _options = options.Value;
    }

    public async Task<string?> GetLatestVersionAsync(CancellationToken cancellationToken = default)
    {
        if (_cache.TryGetValue<string>(CacheKey, out var cachedVersion) && !string.IsNullOrWhiteSpace(cachedVersion))
        {
            return cachedVersion;
        }

        try
        {
            var versions = await _api.GetVersionsAsync(cancellationToken);
            var latest = versions?.FirstOrDefault();

            if (!string.IsNullOrWhiteSpace(latest))
            {
                _cache.Set(CacheKey, latest, TimeSpan.FromHours(_options.DataDragonVersionCacheHours));
                return latest;
            }
        }
        catch
        {
            if (_cache.TryGetValue<string>(CacheKey, out var fallback) && !string.IsNullOrWhiteSpace(fallback))
            {
                return fallback;
            }
        }

        return null;
    }
}
