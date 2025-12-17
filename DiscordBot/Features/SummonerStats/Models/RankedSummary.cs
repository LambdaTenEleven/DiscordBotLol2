namespace DiscordBot.Features.SummonerStats.Models;

public sealed class RankedSummary
{
    public string Tier { get; set; } = string.Empty;

    public string Rank { get; set; } = string.Empty;

    public int LeaguePoints { get; set; }

    public int Wins { get; set; }

    public int Losses { get; set; }

    public double WinRate { get; set; }
}
