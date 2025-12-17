using System.Net.Http;
using System.Net.Http.Headers;
using DiscordBot.Common.Configuration;
using Microsoft.Extensions.Options;

namespace DiscordBot.Integrations.Riot;

public sealed class RiotAuthHeaderHandler : DelegatingHandler
{
    private readonly RiotOptions _options;

    public RiotAuthHeaderHandler(IOptions<RiotOptions> options)
    {
        _options = options.Value;
    }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        if (!request.Headers.Contains("X-Riot-Token") && !string.IsNullOrWhiteSpace(_options.ApiKey))
        {
            request.Headers.TryAddWithoutValidation("X-Riot-Token", _options.ApiKey);
        }

        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        return base.SendAsync(request, cancellationToken);
    }
}
