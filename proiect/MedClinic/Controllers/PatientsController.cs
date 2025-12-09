using Grpc.Net.Client;
using MedClinic_gRPCService;
using Microsoft.AspNetCore.Mvc;

namespace MedClinic.Controllers
{
    public class PatientsController : Controller
    {
        private readonly GrpcChannel channel;
        public PatientsController()
        {
            channel = GrpcChannel.ForAddress("https://localhost:7267");
        }
        [HttpGet]
        public IActionResult Index()
        {
            var client = new PatientService.PatientServiceClient(channel);
            var patients = client.GetAll(new Empty());
            return View(patients);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(PatientModel patient)
        {
            if (ModelState.IsValid)
            {
                var client = new PatientService.PatientServiceClient(channel);
                var result = client.Insert(patient);
                return RedirectToAction(nameof(Index));
            }
            return View(patient);
        }
        public IActionResult Delete(int id)
        {
            var client = new PatientService.PatientServiceClient(channel);
            var patient = client.Get(new PatientId { Id = id });
            return RedirectToAction(nameof(Index));
        }
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var client = new PatientService.PatientServiceClient(channel);
            client.Delete(new PatientId { Id = id });
            return RedirectToAction(nameof(Index));
        }
    }
}
