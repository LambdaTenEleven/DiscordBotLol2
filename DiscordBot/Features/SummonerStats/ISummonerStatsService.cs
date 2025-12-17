using DiscordBot.Features.SummonerStats.Models;

namespace DiscordBot.Features.SummonerStats;

public interface ISummonerStatsService
{
    Task<SummonerSummary> GetSummonerSummaryAsync(string gameName, string tagLine, CancellationToken cancellationToken = default);
}
