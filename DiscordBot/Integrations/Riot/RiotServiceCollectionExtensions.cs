using DiscordBot.Common.Configuration;
using DiscordBot.Integrations.Riot.Clients;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Refit;

namespace DiscordBot.Integrations.Riot;

public static class RiotServiceCollectionExtensions
{
    public static IServiceCollection AddRiotApiClients(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<RiotOptions>(configuration.GetSection(RiotOptions.SectionName));
        services.AddTransient<RiotAuthHeaderHandler>();

        services.AddRefitClient<IRiotAccountApi>()
            .ConfigureHttpClient((sp, client) =>
            {
                var options = sp.GetRequiredService<IOptions<RiotOptions>>().Value;
                client.BaseAddress = new Uri(options.RegionalBaseUrl);
            })
            .AddHttpMessageHandler<RiotAuthHeaderHandler>();

        services.AddRefitClient<IRiotSummonerApi>()
            .ConfigureHttpClient((sp, client) =>
            {
                var options = sp.GetRequiredService<IOptions<RiotOptions>>().Value;
                client.BaseAddress = new Uri(options.PlatformBaseUrl);
            })
            .AddHttpMessageHandler<RiotAuthHeaderHandler>();

        services.AddRefitClient<IRiotLeagueApi>()
            .ConfigureHttpClient((sp, client) =>
            {
                var options = sp.GetRequiredService<IOptions<RiotOptions>>().Value;
                client.BaseAddress = new Uri(options.PlatformBaseUrl);
            })
            .AddHttpMessageHandler<RiotAuthHeaderHandler>();

        services.AddRefitClient<IRiotMatchApi>()
            .ConfigureHttpClient((sp, client) =>
            {
                var options = sp.GetRequiredService<IOptions<RiotOptions>>().Value;
                client.BaseAddress = new Uri(options.RegionalBaseUrl);
            })
            .AddHttpMessageHandler<RiotAuthHeaderHandler>();

        return services;
    }
}
