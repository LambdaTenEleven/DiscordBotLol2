using System.Net.Http;
using DiscordBot.Features.SummonerStats.Models;
using DiscordBot.Integrations.Riot.Clients;
using DiscordBot.Integrations.Riot.Dtos;
using DiscordBot.Integrations.Riot.StaticData;
using Refit;

namespace DiscordBot.Features.SummonerStats;

public sealed class SummonerStatsService : ISummonerStatsService
{
    private readonly IRiotAccountApi _accountApi;
    private readonly IRiotSummonerApi _summonerApi;
    private readonly IRiotMatchApi _matchApi;
    private readonly IDataDragonVersionProvider _versionProvider;

    public SummonerStatsService(
        IRiotAccountApi accountApi,
        IRiotSummonerApi summonerApi,
        IRiotMatchApi matchApi,
        IDataDragonVersionProvider versionProvider)
    {
        _accountApi = accountApi;
        _summonerApi = summonerApi;
        _matchApi = matchApi;
        _versionProvider = versionProvider;
    }

    public async Task<SummonerSummary> GetSummonerSummaryAsync(string gameName, string tagLine, CancellationToken cancellationToken = default)
    {
        var account = await _accountApi.GetByRiotIdAsync(gameName, tagLine, cancellationToken);
        var summoner = await TryGetSummonerAsync(account.Puuid, cancellationToken);

        var matchIds = await _matchApi.GetRecentMatchIdsAsync(account.Puuid, 3, cancellationToken);
        if (matchIds.Count == 0)
        {
            throw new InvalidOperationException("No recent matches found.");
        }

        var recentGames = new List<RecentGame>();
        string encryptedSummonerId = string.Empty;
        long summonerLevel = summoner?.SummonerLevel ?? 0;

        foreach (var matchId in matchIds)
        {
            var match = await _matchApi.GetMatchAsync(matchId, cancellationToken);
            var participant = match.Info.Participants.FirstOrDefault(p =>
                string.Equals(p.Puuid, account.Puuid, StringComparison.OrdinalIgnoreCase));

            if (participant == null)
            {
                continue;
            }

            if (string.IsNullOrWhiteSpace(encryptedSummonerId))
            {
                encryptedSummonerId = participant.SummonerId;
            }

            if (summonerLevel == 0)
            {
                summonerLevel = participant.SummonerLevel;
            }

            recentGames.Add(new RecentGame
            {
                Champion = participant.ChampionName,
                Kills = participant.Kills,
                Deaths = participant.Deaths,
                Assists = participant.Assists,
                Win = participant.Win,
                Duration = TimeSpan.FromSeconds(match.Info.GameDuration)
            });
        }

        var ddVersion = await _versionProvider.GetLatestVersionAsync(cancellationToken);
        var profileIconId = summoner?.ProfileIconId ?? 0;
        var profileIconUrl = BuildProfileIconUrl(ddVersion, profileIconId);

        return new SummonerSummary
        {
            GameName = account.GameName,
            TagLine = account.TagLine,
            SummonerLevel = summonerLevel,
            ProfileIconId = profileIconId,
            ProfileIconUrl = profileIconUrl,
            RecentGames = recentGames
        };
    }

    private async Task<SummonerDto?> TryGetSummonerAsync(string puuid, CancellationToken cancellationToken)
    {
        try
        {
            return await _summonerApi.GetByPuuidAsync(puuid, cancellationToken);
        }
        catch (ApiException)
        {
            return null;
        }
        catch (HttpRequestException)
        {
            return null;
        }
    }

    private static string? BuildProfileIconUrl(string? version, int profileIconId)
    {
        if (string.IsNullOrWhiteSpace(version) || profileIconId <= 0)
        {
            return null;
        }

        return $"https://ddragon.leagueoflegends.com/cdn/{version}/img/profileicon/{profileIconId}.png";
    }
}
