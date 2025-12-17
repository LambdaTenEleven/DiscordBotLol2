using System.Text.Json.Serialization;

namespace DiscordBot.Integrations.Riot.Dtos;

public sealed class MatchInfoDto
{
    [JsonPropertyName("gameDuration")]
    public long GameDuration { get; set; }

    [JsonPropertyName("participants")]
    public List<MatchParticipantDto> Participants { get; set; } = new();
}
