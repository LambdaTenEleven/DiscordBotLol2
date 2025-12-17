using System.Text.Json.Serialization;

namespace DiscordBot.Integrations.Riot.Dtos;

public sealed class MatchDto
{
    [JsonPropertyName("info")]
    public MatchInfoDto Info { get; set; } = new();
}
