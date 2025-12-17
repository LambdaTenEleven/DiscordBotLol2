using Discord;

namespace DiscordBot.Common.Discord;

public sealed class EmbedFactory
{
    private static readonly Color DefaultColor = new(114, 137, 218);

    public EmbedBuilder Create(string title, Color? color = null)
    {
        return new EmbedBuilder()
            .WithTitle(title)
            .WithColor(color ?? DefaultColor)
            .WithCurrentTimestamp();
    }
}
