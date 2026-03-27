using AuraCast.Application.Interfaces;
using AuraCast.Domain.Entidades;
using System.Text.Json;

namespace AuraCast.Infrastructure.Integracao
{
    public class OpenWeatherMapService : IMeteorologiaExternaService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey = "ec93c133ad88b333d3b28fc27e5190dd";
        private const string BaseUrl = "http://api.openweathermap.org/data/2.5/weather";

        public OpenWeatherMapService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<Previsao> ObterPrevisaoPorCidadeAsync(string cidade)
        {
            var url = $"{BaseUrl}?q={cidade}&units=metric&appid={_apiKey}&lang=pt_br";
            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();
            var jsonString = await response.Content.ReadAsStringAsync();

            using var documentoJson = JsonDocument.Parse(jsonString);
            var raiz = documentoJson.RootElement;

            var temperaturaReal = raiz.GetProperty("main").GetProperty("temp").GetDouble();
            var condicaoReal = raiz.GetProperty("weather")[0].GetProperty("description").GetString();

            return new Previsao
            {
                Cidade = cidade,
                TemperaturaCelsius = temperaturaReal,
                Condicao = condicaoReal ?? "Desconhecida",
                DataCache = DateTime.UtcNow
            };
        }
    }
}