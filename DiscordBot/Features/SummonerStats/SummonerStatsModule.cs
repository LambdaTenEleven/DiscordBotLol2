using Discord.Interactions;
using Discord.WebSocket;
using DiscordBot.Common.Discord;
using DiscordBot.Features.SummonerStats.Formatting;

namespace DiscordBot.Features.SummonerStats;

[Group("lol", "League of Legends commands")]
public sealed class SummonerStatsModule : InteractionModuleBase<SocketInteractionContext>
{
    private readonly ISummonerStatsService _service;
    private readonly SummonerStatsEmbed _embed;
    private readonly InteractionErrorHandler _errorHandler;

    public SummonerStatsModule(
        ISummonerStatsService service,
        SummonerStatsEmbed embed,
        InteractionErrorHandler errorHandler)
    {
        _service = service;
        _embed = embed;
        _errorHandler = errorHandler;
    }

    [SlashCommand("summoner", "Lookup League of Legends summoner stats.")]
    public async Task SummonerAsync(string gameName, string tagLine)
    {
        try
        {
            await DeferAsync(ephemeral: true);

            var summary = await _service.GetSummonerSummaryAsync(gameName, tagLine);
            var embed = _embed.Build(summary);

            await FollowupAsync(embed: embed, ephemeral: true);
        }
        catch (Exception exception)
        {
            await _errorHandler.HandleAsync(Context, exception);
        }
    }
}
