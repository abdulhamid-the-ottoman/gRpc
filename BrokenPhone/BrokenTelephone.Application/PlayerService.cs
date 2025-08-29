// BrokenTelephone/BrokenTelephone.Application/PlayerService.cs
namespace BrokenTelephone.Application;

using BrokenTelephone.Domain;
using Microsoft.Extensions.Logging;

public class PlayerService
{
    private readonly IPlayerClient _playerClient;
    private readonly ILogger<PlayerService> _logger;

    public PlayerService(IPlayerClient playerClient, ILogger<PlayerService> logger)
    {
        _playerClient = playerClient;
        _logger = logger;
    }

    public async Task<BrokenTelephoneResponse> ProcessMessageAsync(BrokenTelephoneRequest request)
    {
        _logger.LogInformation("Application layer received message: {Message}", request.Message);
        // Here you could add more complex application logic if needed.
        return await _playerClient.ForwardMessageAsync(request.Message);
    }
}