using DiscordBot.Integrations.Riot.Dtos;
using Refit;

namespace DiscordBot.Integrations.Riot.Clients;

public interface IRiotMatchApi
{
    [Get("/lol/match/v5/matches/by-puuid/{puuid}/ids")]
    Task<IReadOnlyList<string>> GetRecentMatchIdsAsync(string puuid, [AliasAs("count")] int count = 3, CancellationToken cancellationToken = default);

    [Get("/lol/match/v5/matches/{matchId}")]
    Task<MatchDto> GetMatchAsync(string matchId, CancellationToken cancellationToken = default);
}
