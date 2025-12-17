namespace DiscordBot.Features.SummonerStats.Models;

public sealed class SummonerSummary
{
    public string GameName { get; set; } = string.Empty;

    public string TagLine { get; set; } = string.Empty;

    public long SummonerLevel { get; set; }

    public int ProfileIconId { get; set; }

    public string? ProfileIconUrl { get; set; }

    public IReadOnlyList<RecentGame> RecentGames { get; set; } = Array.Empty<RecentGame>();
}
