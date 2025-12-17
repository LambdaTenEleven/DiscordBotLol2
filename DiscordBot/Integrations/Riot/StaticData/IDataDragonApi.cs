using Refit;

namespace DiscordBot.Integrations.Riot.StaticData;

public interface IDataDragonApi
{
    [Get("/api/versions.json")]
    Task<List<string>?> GetVersionsAsync(CancellationToken cancellationToken = default);
}
