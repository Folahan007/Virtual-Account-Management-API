using Virtual_Account_Management_API.VirtualAccount.Application.Enums;

namespace Virtual_Account_Management_API.VirtualAccount.Application.Services.Business_Logic.Interfaces
{
    public interface IHttpClientService
    {
        Task<TResponse?> SendAsync<TRequest, TResponse>(HttpMethod method, string url, TRequest? body = default, Dictionary<string, string>? headers = null, PayloadFormat format = PayloadFormat.Json);
    }
}
