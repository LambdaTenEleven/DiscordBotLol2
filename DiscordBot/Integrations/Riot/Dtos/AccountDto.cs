using System.Text.Json.Serialization;

namespace DiscordBot.Integrations.Riot.Dtos;

public sealed class AccountDto
{
    [JsonPropertyName("puuid")]
    public string Puuid { get; set; } = string.Empty;

    [JsonPropertyName("gameName")]
    public string GameName { get; set; } = string.Empty;

    [JsonPropertyName("tagLine")]
    public string TagLine { get; set; } = string.Empty;
}
