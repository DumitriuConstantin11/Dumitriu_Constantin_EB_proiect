using MedClinic.Models;
namespace MedClinic.Services
{
    public class PredictionService : IPredictionService
    {
        private readonly HttpClient _httpClient;
        public PredictionService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public async Task<float> PredictCostAsync(InsuranceModelInput input)
        {
            var response = await _httpClient.PostAsJsonAsync("/predict", input);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<InsuranceModelOutput>();
            return result.Score;
        }
    }
}
