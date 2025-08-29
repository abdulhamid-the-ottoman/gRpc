// --- Infrastructure Layer ---
// BrokenTelephone/BrokenTelephone.Infrastructure/PlayerClient.cs
namespace BrokenTelephone.Infrastructure;

using BrokenTelephone.Domain;
using Grpc.Net.Client;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

public class PlayerClient : IPlayerClient
{
    private readonly ILogger<PlayerClient> _logger;
    private readonly string _nextPlayerAddress;

public PlayerClient(IConfiguration configuration, ILogger<PlayerClient> logger)
{
    _logger = logger;

    // Get the next player address from environment or default to brokentelephone-java:50051
    _nextPlayerAddress = configuration["NEXT_PLAYER"] ?? "brokentelephone-java:50051";

    // Remove any leading http:// or https:// if present
    if (_nextPlayerAddress.StartsWith("http://", StringComparison.OrdinalIgnoreCase))
    {
        _nextPlayerAddress = _nextPlayerAddress.Substring(7); // Remove http://
    }
    else if (_nextPlayerAddress.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
    {
        _nextPlayerAddress = _nextPlayerAddress.Substring(8); // Remove https://
    }

    // Ensure the scheme is added correctly
    _nextPlayerAddress = "http://" + _nextPlayerAddress;

    _logger.LogInformation("Forwarding to normalized next player URL: {Next}", _nextPlayerAddress);
}


    public async Task<BrokenTelephoneResponse> ForwardMessageAsync(string message)
    {
        _logger.LogInformation("Infrastructure layer forwarding to next player at {Address}", _nextPlayerAddress);

        using var channel = GrpcChannel.ForAddress(_nextPlayerAddress);
        var client = new BrokenTelephone.BrokenTelephoneClient(channel);

        var response = await client.SaySomethingAsync(
            new BrokenTelephoneRequest { Message = message }
        );

        return response;
    }
}