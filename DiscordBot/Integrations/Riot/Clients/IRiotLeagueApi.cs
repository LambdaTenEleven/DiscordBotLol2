using DiscordBot.Integrations.Riot.Dtos;
using Refit;

namespace DiscordBot.Integrations.Riot.Clients;

public interface IRiotLeagueApi
{
    [Get("/lol/league/v4/entries/by-summoner/{encryptedSummonerId}")]
    Task<IReadOnlyList<LeagueEntryDto>> GetEntriesAsync(string encryptedSummonerId, CancellationToken cancellationToken = default);
}
