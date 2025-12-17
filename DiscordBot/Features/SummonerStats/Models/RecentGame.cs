namespace DiscordBot.Features.SummonerStats.Models;

public sealed class RecentGame
{
    public string Champion { get; set; } = string.Empty;

    public int Kills { get; set; }

    public int Deaths { get; set; }

    public int Assists { get; set; }

    public bool Win { get; set; }

    public TimeSpan Duration { get; set; }
}
