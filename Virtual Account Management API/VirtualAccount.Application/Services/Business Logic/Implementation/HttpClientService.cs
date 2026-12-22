using System.Text;
using System.Text.Json;
using Virtual_Account_Management_API.VirtualAccount.Application.Enums;
using Virtual_Account_Management_API.VirtualAccount.Application.Services.Business_Logic.Interfaces;
using static Virtual_Account_Management_API.VirtualAccount.Application.Services.Business_Logic.Implementation.HttpClientService;

namespace Virtual_Account_Management_API.VirtualAccount.Application.Services.Business_Logic.Implementation
{
    public class HttpClientService : IHttpClientService
    {
        private readonly HttpClient _httpClient;

        public HttpClientService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };
        public async Task<TResponse?> SendAsync<TRequest, TResponse>(
        HttpMethod method,
        string url,
        TRequest? body = default,
        Dictionary<string, string>? headers = null,
        PayloadFormat format = PayloadFormat.Json)
        
        {
            using var request = new HttpRequestMessage(method, url);

            if (body is not null)
            {
                request.Content = format switch
                {
                    PayloadFormat.Json => CreateJsonContent(body),
                    PayloadFormat.PlainText => CreatePlainTextContent(body),
                    _ => throw new ArgumentOutOfRangeException(nameof(format))
                };
            }

            if (headers is not null)
            {
                foreach (var header in headers)
                {
                    if (!request.Headers.TryAddWithoutValidation(
                            header.Key, header.Value))
                    {
                        request.Content?.Headers.TryAddWithoutValidation(
                            header.Key, header.Value);
                    }
                }
            }

            using var response = await _httpClient.SendAsync(request);

            var responseContent = await response.Content.ReadAsStringAsync();

            if (string.IsNullOrWhiteSpace(responseContent))
                return default;

            return JsonSerializer.Deserialize<TResponse>( responseContent,JsonOptions);
        }

        private static HttpContent CreatePlainTextContent(object payload)
        {
            return new StringContent(
                payload.ToString()!,
                Encoding.UTF8,
                "text/plain");
        }

        private static HttpContent CreateJsonContent(object payload)
        {
            return JsonContent.Create(payload);
        }
    }
}