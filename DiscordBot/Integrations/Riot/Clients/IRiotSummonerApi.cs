using DiscordBot.Integrations.Riot.Dtos;
using Refit;

namespace DiscordBot.Integrations.Riot.Clients;

public interface IRiotSummonerApi
{
    [Get("/lol/summoner/v4/summoners/by-puuid/{puuid}")]
    Task<SummonerDto> GetByPuuidAsync(string puuid, CancellationToken cancellationToken = default);
}
