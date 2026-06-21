using System.Text.Json;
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

        public async Task<TResponse?> SendAsync<TRequest, TResponse>(HttpMethod method,
        string url,
        TRequest? body = default,
        Dictionary<string, string>? headers = null)
        {
            var request = new HttpRequestMessage(method, url);

            if (body is not null)
            {
                request.Content = JsonContent.Create(body);
            }

            if (headers is not null)
            {
                foreach (var header in headers)
                {
                    request.Headers.TryAddWithoutValidation(
                        header.Key,
                        header.Value);
                }
            }

            var response = await _httpClient.SendAsync(request);
            //if (!response.IsSuccessStatusCode)
            //{
            //    return default;
            //}

            var strResponse = await response.Content.ReadAsStringAsync();
            if (string.IsNullOrWhiteSpace(strResponse))
            {
                return default;
            }

           // response.EnsureSuccessStatusCode(); not needed really

           var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            return JsonSerializer.Deserialize<TResponse>(strResponse, options);

        }
    }
}