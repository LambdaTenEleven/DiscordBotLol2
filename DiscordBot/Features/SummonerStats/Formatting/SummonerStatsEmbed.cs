using System.Text;
using Discord;
using DiscordBot.Common.Discord;
using DiscordBot.Features.SummonerStats.Models;

namespace DiscordBot.Features.SummonerStats.Formatting;

public sealed class SummonerStatsEmbed
{
    private readonly EmbedFactory _embedFactory;

    public SummonerStatsEmbed(EmbedFactory embedFactory)
    {
        _embedFactory = embedFactory;
    }

    public Embed Build(SummonerSummary summary)
    {
        var embed = _embedFactory.Create($"{summary.GameName}#{summary.TagLine} - LoL Profile");

        embed.AddField("Summoner Level", summary.SummonerLevel, inline: true);
        embed.AddField("Recent Matches", FormatRecentMatches(summary.RecentGames), inline: false);

        if (!string.IsNullOrWhiteSpace(summary.ProfileIconUrl))
        {
            embed.WithThumbnailUrl(summary.ProfileIconUrl);
        }

        return embed.Build();
    }

    private static string FormatRecentMatches(IEnumerable<RecentGame> games)
    {
        var builder = new StringBuilder();
        var index = 1;

        foreach (var game in games)
        {
            builder.Append($"#{index} {game.Champion} - {game.Kills}/{game.Deaths}/{game.Assists} - ");
            builder.Append(game.Win ? "Win" : "Loss");
            builder.Append(" - ");
            builder.AppendLine(FormatDuration(game.Duration));
            index++;
        }

        return builder.Length == 0 ? "No recent matches found." : builder.ToString();
    }

    private static string FormatDuration(TimeSpan duration)
    {
        return $"{(int)duration.TotalMinutes}m {duration.Seconds:D2}s";
    }
}
