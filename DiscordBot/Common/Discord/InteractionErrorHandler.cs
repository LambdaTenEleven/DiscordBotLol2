using Discord;
using Discord.Interactions;
using Refit;
using System.Net;

namespace DiscordBot.Common.Discord;

public sealed class InteractionErrorHandler
{
    private readonly EmbedFactory _embedFactory;

    public InteractionErrorHandler(EmbedFactory embedFactory)
    {
        _embedFactory = embedFactory;
    }

    public async Task HandleAsync(IInteractionContext context, Exception exception)
    {
        var message = exception switch
        {
            ApiException apiException => MapApiException(apiException),
            InvalidOperationException invalidOperation => invalidOperation.Message,
            _ => "Something went wrong. Please try again."
        };

        var embed = _embedFactory.Create("Error", Color.DarkRed)
            .WithDescription(message)
            .Build();

        if (context.Interaction.HasResponded)
        {
            await context.Interaction.FollowupAsync(embed: embed, ephemeral: true);
            return;
        }

        await context.Interaction.RespondAsync(embed: embed, ephemeral: true);
    }

    private static string MapApiException(ApiException exception)
    {
        return exception.StatusCode switch
        {
            HttpStatusCode.NotFound => "Summoner not found.",
            (HttpStatusCode)429 => "Rate limited, try again later.",
            _ => $"Riot API error: {(int)exception.StatusCode}"
        };
    }
}
