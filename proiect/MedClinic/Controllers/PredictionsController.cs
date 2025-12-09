using Microsoft.AspNetCore.Mvc;
using MedClinic.Models;
using MedClinic.Services;
using MedClinic.Data;
namespace MedClinic.Controllers
{
    public class PredictionsController : Controller
    {
        private readonly MedClinicContext _context;
        private readonly IPredictionService _predictionService;

        public PredictionsController(MedClinicContext context, IPredictionService predictionService)
        {
            _context = context;
            _predictionService = predictionService;
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(InsuranceModelInput input)
        {
            if (ModelState.IsValid)
            {
                var predictedCost = await _predictionService.PredictCostAsync(input);
                var history = new InsurancePrediction
                {
                    Age = input.Age,
                    BMI = input.Bmi,
                    Smoker = input.Smoker ? "yes" : "no",
                    PredictedCost = predictedCost,
                    PredictionDate = DateTime.Now
                };
                _context.InsurancePrediction.Add(history);
                await _context.SaveChangesAsync();

                ViewBag.Result = predictedCost;
                ViewBag.Message = "Prediction saved";

            }
            return View(input);
        }
        public IActionResult Index()
        {
            var history = _context.InsurancePrediction.OrderByDescending(x => x.PredictionDate).ToList();
            return View(history);
        }

    }
}
