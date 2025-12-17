using DiscordBot.Integrations.Riot.Dtos;
using Refit;

namespace DiscordBot.Integrations.Riot.Clients;

public interface IRiotAccountApi
{
    [Get("/riot/account/v1/accounts/by-riot-id/{gameName}/{tagLine}")]
    Task<AccountDto> GetByRiotIdAsync(string gameName, string tagLine, CancellationToken cancellationToken = default);
}
