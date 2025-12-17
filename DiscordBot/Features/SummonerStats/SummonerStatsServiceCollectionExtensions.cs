using DiscordBot.Common.Discord;
using DiscordBot.Features.SummonerStats.Formatting;
using DiscordBot.Integrations.Riot.StaticData;
using Microsoft.Extensions.DependencyInjection;
using Refit;

namespace DiscordBot.Features.SummonerStats;

public static class SummonerStatsServiceCollectionExtensions
{
    public static IServiceCollection AddSummonerStatsFeature(this IServiceCollection services)
    {
        services.AddMemoryCache();

        services.AddSingleton<EmbedFactory>();
        services.AddSingleton<InteractionErrorHandler>();
        services.AddSingleton<SummonerStatsEmbed>();
        services.AddTransient<ISummonerStatsService, SummonerStatsService>();
        services.AddSingleton<IDataDragonVersionProvider, DataDragonVersionProvider>();
        services.AddRefitClient<IDataDragonApi>()
            .ConfigureHttpClient(client =>
            {
                client.BaseAddress = new Uri("https://ddragon.leagueoflegends.com");
            });

        return services;
    }
}
