using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Soenneker.Extensions.Configuration;
using Soenneker.Twilio.Client.Abstract;
using System.Threading;
using System.Threading.Tasks;
using Soenneker.Asyncs.Initializers;
using Twilio;

namespace Soenneker.Twilio.Client;

/// <inheritdoc cref="ITwilioClientUtil" />
public sealed class TwilioClientUtil : ITwilioClientUtil
{
    private readonly AsyncInitializer<TwilioClientUtil> _client;
    private (IConfiguration Configuration, ILogger<TwilioClientUtil> Logger) _settings;

    public TwilioClientUtil(IConfiguration configuration, ILogger<TwilioClientUtil> logger)
    {
        _settings = (configuration, logger);
        _client = new AsyncInitializer<TwilioClientUtil>(static provider =>
        {
            if (provider._settings.Logger.IsEnabled(LogLevel.Debug))
                provider._settings.Logger.LogDebug("Initializing Twilio client...");

            var accountSid = provider._settings.Configuration.GetStringStrict("Twilio:AccountSid");
            var authToken = provider._settings.Configuration.GetStringStrict("Twilio:AuthToken");

            TwilioClient.Init(accountSid, authToken);
            provider._settings = default;
        });
    }

    public void InitSync(CancellationToken cancellationToken = default)
    {
        _client.InitSync(this, cancellationToken);
    }

    public ValueTask Init(CancellationToken cancellationToken = default)
    {
        return _client.Init(this, cancellationToken);
    }

    /// <summary>
    /// Releases resources used by the current instance.
    /// </summary>
    public void Dispose()
    {
        _client.Dispose();
    }

    /// <summary>
    /// Asynchronously releases resources used by the current instance.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    public ValueTask DisposeAsync()
    {
        return _client.DisposeAsync();
    }
}
