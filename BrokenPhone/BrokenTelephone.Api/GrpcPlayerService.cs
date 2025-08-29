// --- API (Presentation) Layer ---
// BrokenTelephone/BrokenTelephone.Api/Services/GrpcPlayerService.cs
namespace BrokenTelephone.Api.Services;

using Grpc.Core;
using BrokenTelephone.Application;
using BrokenTelephone.Domain; // For request/response types

public class GrpcPlayerService : BrokenTelephone.BrokenTelephoneBase
{
    private readonly PlayerService _applicationService;
    private readonly ILogger<GrpcPlayerService> _logger;

    public GrpcPlayerService(PlayerService applicationService, ILogger<GrpcPlayerService> logger)
    {
        _applicationService = applicationService;
        _logger = logger;
    }

    public override async Task<BrokenTelephoneResponse> SaySomething(
        BrokenTelephoneRequest request,
        ServerCallContext context)
    {
        _logger.LogInformation("API layer received gRPC request for message: {Message}", request.Message);
        return await _applicationService.ProcessMessageAsync(request);
    }
}