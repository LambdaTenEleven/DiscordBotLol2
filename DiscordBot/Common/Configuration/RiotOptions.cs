namespace DiscordBot.Common.Configuration;

public sealed class RiotOptions
{
    public const string SectionName = "Riot";

    public string ApiKey { get; set; } = string.Empty;

    public string PlatformBaseUrl { get; set; } = "https://euw1.api.riotgames.com";

    public string RegionalBaseUrl { get; set; } = "https://europe.api.riotgames.com";

    public int DataDragonVersionCacheHours { get; set; } = 12;
}
