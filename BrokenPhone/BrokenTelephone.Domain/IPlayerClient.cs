// BrokenTelephone/BrokenTelephone.Domain/IPlayerClient.cs
namespace BrokenTelephone.Domain;

public interface IPlayerClient
{
    Task<BrokenTelephoneResponse> ForwardMessageAsync(string message);
}