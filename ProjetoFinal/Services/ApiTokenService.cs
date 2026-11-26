
using System.Net.Http.Json;

namespace ProjetoFinal.Services
{
    public class ApiTokenService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        private string? _token;
        private DateTime _expiracao;

        private readonly SemaphoreSlim _semaphore = new(1, 1);

        public ApiTokenService(
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        public async Task<string> ObterTokenAsync()
        {
            if (!string.IsNullOrEmpty(_token) &&
                DateTime.UtcNow < _expiracao)
            {
                return _token;
            }

            await _semaphore.WaitAsync();

            try
            {
                if (!string.IsNullOrEmpty(_token) &&
                    DateTime.UtcNow < _expiracao)
                {
                    return _token;
                }

                var cpf = _configuration["ApiAdmin:CPF"];
                var senha = _configuration["ApiAdmin:Senha"];

                if (string.IsNullOrWhiteSpace(cpf) ||
                    string.IsNullOrWhiteSpace(senha))
                {
                    throw new InvalidOperationException(
                        "Credenciais ApiAdmin não configuradas.");
                }

                var client = _httpClientFactory.CreateClient("API");

                var dados = new
                {
                    CPF = cpf,
                    Senha = senha
                };

                var response = await client.PostAsJsonAsync(
                    "Auth/login", dados);

                response.EnsureSuccessStatusCode();

                var resultado =
                    await response.Content.ReadFromJsonAsync<LoginResposta>();

                if (resultado == null ||
                    string.IsNullOrWhiteSpace(resultado.Token))
                {
                    throw new InvalidOperationException(
                        "A API não retornou um token válido.");
                }

                _token = resultado.Token;

                // Renovamos o token um pouco antes da expiração.
                _expiracao = DateTime.UtcNow.AddMinutes(55);

                return _token;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        private class LoginResposta
        {
            public string Token { get; set; } = string.Empty;
            public string Tipo { get; set; } = string.Empty;
            public DateTime ExpiraEm { get; set; }
        }
    }
}
