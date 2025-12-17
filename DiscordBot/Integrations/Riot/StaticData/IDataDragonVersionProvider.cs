namespace DiscordBot.Integrations.Riot.StaticData;

public interface IDataDragonVersionProvider
{
    Task<string?> GetLatestVersionAsync(CancellationToken cancellationToken = default);
}
