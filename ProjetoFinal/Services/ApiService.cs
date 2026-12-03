
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace ProjetoFinal.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;
        private readonly ApiTokenService _tokenService;

        public ApiService(
            HttpClient httpClient,
            ApiTokenService tokenService)
        {
            _httpClient = httpClient;
            _tokenService = tokenService;
        }

        private async Task<HttpResponseMessage> EnviarAsync(
            HttpMethod metodo,
            string endpoint,
            object? dados = null)
        {
            var token = await _tokenService.ObterTokenAsync();

            var requisicao = new HttpRequestMessage(metodo, endpoint);

            requisicao.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            if (dados != null)
            {
                requisicao.Content = JsonContent.Create(dados);
            }

            return await _httpClient.SendAsync(requisicao);
        }

        public async Task<T?> GetAsync<T>(string endpoint)
        {
            using var response = await EnviarAsync(
                HttpMethod.Get, endpoint);

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<T>();
        }

        public async Task<TResponse?> PostAsync<TRequest, TResponse>(
            string endpoint,
            TRequest dados)
        {
            using var response = await EnviarAsync(
                HttpMethod.Post, endpoint, dados);

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<TResponse>();
        }

        public async Task<TResponse?> PutAsync<TRequest, TResponse>(
            string endpoint,
            TRequest dados)
        {
            using var response = await EnviarAsync(
                HttpMethod.Put, endpoint, dados);

            response.EnsureSuccessStatusCode();

            if (response.StatusCode == System.Net.HttpStatusCode.NoContent ||
                response.Content.Headers.ContentLength == 0)
            {
                return default;
            }

            return await response.Content.ReadFromJsonAsync<TResponse>();
        }

        public async Task<TResponse?> PatchAsync<TRequest, TResponse>(
            string endpoint,
            TRequest dados)
        {
            using var response = await EnviarAsync(
                HttpMethod.Patch, endpoint, dados);

            response.EnsureSuccessStatusCode();

            if (response.StatusCode == System.Net.HttpStatusCode.NoContent ||
                response.Content.Headers.ContentLength == 0)
            {
                return default;
            }

            return await response.Content.ReadFromJsonAsync<TResponse>();
        }

        public async Task DeleteAsync(string endpoint)
        {
            using var response = await EnviarAsync(
                HttpMethod.Delete, endpoint);

            response.EnsureSuccessStatusCode();
        }
    }
}
