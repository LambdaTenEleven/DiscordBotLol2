using System.Reflection;
using Discord;
using Discord.Interactions;
using Discord.WebSocket;
using DiscordBot.Common.Configuration;
using DiscordBot.Features.SummonerStats;
using DiscordBot.Integrations.Riot;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

var builder = Host.CreateDefaultBuilder(args)
    .ConfigureAppConfiguration((context, config) =>
    {
        config.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
        config.AddUserSecrets<Program>(optional: true);
        config.AddEnvironmentVariables();
    })
    .ConfigureServices((context, services) =>
    {
        services.Configure<DiscordOptions>(context.Configuration.GetSection(DiscordOptions.SectionName));
        services.AddRiotApiClients(context.Configuration);
        services.AddSummonerStatsFeature();

        services.AddSingleton(new DiscordSocketClient(new DiscordSocketConfig
        {
            GatewayIntents = GatewayIntents.AllUnprivileged,
            AlwaysDownloadUsers = false
        }));

        services.AddSingleton(new InteractionServiceConfig
        {
            UseCompiledLambda = true
        });
        services.AddSingleton(sp =>
        {
            var client = sp.GetRequiredService<DiscordSocketClient>();
            var config = sp.GetRequiredService<InteractionServiceConfig>();
            return new InteractionService(client, config);
        });

        services.AddLogging(logging =>
        {
            logging.ClearProviders();
            logging.AddSimpleConsole();
        });
    });

using var host = builder.Build();

var logger = host.Services.GetRequiredService<ILoggerFactory>().CreateLogger("DiscordBot");
var discordOptions = host.Services.GetRequiredService<IOptions<DiscordOptions>>().Value;

if (string.IsNullOrWhiteSpace(discordOptions.Token))
{
    logger.LogError("Discord token is not configured. Set Discord:Token.");
    return;
}

var client = host.Services.GetRequiredService<DiscordSocketClient>();
var interactionService = host.Services.GetRequiredService<InteractionService>();
var serviceProvider = host.Services;

client.Log += message =>
{
    logger.Log(ConvertLogLevel(message.Severity), message.Exception, message.Message);
    return Task.CompletedTask;
};

interactionService.Log += message =>
{
    logger.Log(ConvertLogLevel(message.Severity), message.Exception, message.Message);
    return Task.CompletedTask;
};

client.Ready += async () =>
{
    await interactionService.AddModulesAsync(Assembly.GetExecutingAssembly(), serviceProvider);

    if (discordOptions.GuildId != 0)
    {
        await interactionService.RegisterCommandsToGuildAsync(discordOptions.GuildId);
        logger.LogInformation("Registered slash commands to guild {GuildId}", discordOptions.GuildId);
    }
    else
    {
        await interactionService.RegisterCommandsGloballyAsync();
        logger.LogInformation("Registered slash commands globally");
    }
};

client.InteractionCreated += async interaction =>
{
    var context = new SocketInteractionContext(client, interaction);
    await interactionService.ExecuteCommandAsync(context, serviceProvider);
};

await client.LoginAsync(TokenType.Bot, discordOptions.Token);
await client.StartAsync();

logger.LogInformation("Discord bot started");

await host.RunAsync();

static LogLevel ConvertLogLevel(LogSeverity severity) =>
    severity switch
    {
        LogSeverity.Critical => LogLevel.Critical,
        LogSeverity.Error => LogLevel.Error,
        LogSeverity.Warning => LogLevel.Warning,
        LogSeverity.Info => LogLevel.Information,
        LogSeverity.Verbose => LogLevel.Debug,
        LogSeverity.Debug => LogLevel.Trace,
        _ => LogLevel.Information
    };
