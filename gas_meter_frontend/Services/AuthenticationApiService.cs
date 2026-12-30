
using System.Net.Http.Json;
using System.Text.Json;
using gas_meter_frontend.Models.Authentication;

namespace gas_meter_frontend.Services
{
    public class AuthenticationApiService
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AuthenticationApiService(
            IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<LoginResponse?> LoginAsync(
            LoginRequest request)
        {
            var client =
                _httpClientFactory.CreateClient("GasMeterAPI");

            try
            {
                var response = await client.PostAsJsonAsync(
                    "api/auth/login",
                    request);

                if (!response.IsSuccessStatusCode)
                {
                    return null;
                }

                var result = await response.Content
                    .ReadFromJsonAsync<LoginApiResponse>();

                return result?.Data;
            }
            catch (HttpRequestException)
            {
                return null;
            }
            catch (JsonException)
            {
                return null;
            }
        }

        private class LoginApiResponse
        {
            public string Message { get; set; } = string.Empty;

            public LoginResponse? Data { get; set; }
        }
    }
}
