using MedClinic.Models;
namespace MedClinic.Services
{
    public interface IPredictionService
    {
        Task<float> PredictCostAsync(InsuranceModelInput input);
    }
}
