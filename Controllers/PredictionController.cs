using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.ML;
using Tudor_Coborzan_Lab4_M.Data;
using Tudor_Coborzan_Lab4_M.Models;
using Tudor_Coborzan_Lab4_M.Models;
using static Plotly.NET.StyleParam;
using static Tudor_Coborzan_Lab4_M.PricePredictionModel;   

namespace Tudor_Coborzan_Lab4_M.Controllers
{
    public class PredictionController : Controller
    {
        private readonly AppDbContext _context;

        // Creăm constructorul pentru a primi baza de date (Dependency Injection)
        public PredictionController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet] // Aceasta permite accesul din browser
        public IActionResult Price()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Price(ModelInput input)
        {
            // Load the model
            MLContext mlContext = new MLContext();
            // Create predection engine related to the loaded train model
            ITransformer mlModel = mlContext.Model.Load("PricePredictionModel.mlnet", out var modelInputSchema);
            var predEngine = mlContext.Model.CreatePredictionEngine<ModelInput,ModelOutput>(mlModel);
            // Try model on sample data to predict fair price
            ModelOutput result = predEngine.Predict(input);
            ViewBag.Price = result.Score;

            var history = new PredictionHistory
            {
                PassengerCount = input.Passenger_count,
                TripTimeInSecs = input.Trip_time_in_secs,
                TripDistance = input.Trip_distance,
                PaymentType = input.Payment_type,
                PredictedPrice = result.Score,
                CreatedAt = DateTime.Now
            };
            _context.PredictionHistories.Add(history);
            await _context.SaveChangesAsync();

            return View(input);
        }

        [HttpGet]
        public IActionResult Duration()
        {
            // Returnează view-ul gol pentru a completa datele
            return View();
        }

        [HttpPost]
        public IActionResult Duration(Tudor_Coborzan_Lab4_M.DurationPredictionModel.ModelInput input)
        {
            // 1. Încărcăm modelul NOU pentru durată
            MLContext mlContext = new MLContext();

            // ATENȚIE: Numele fișierului este cel nou creat la Pasul 1
            ITransformer mlModel = mlContext.Model.Load("DurationPredictionModel.mlnet", out var modelInputSchema);

            // 2. Creăm motorul de predicție specific pentru Durată
            var predEngine = mlContext.Model.CreatePredictionEngine<Tudor_Coborzan_Lab4_M.DurationPredictionModel.ModelInput, Tudor_Coborzan_Lab4_M.DurationPredictionModel.ModelOutput>(mlModel);

            // 3. Facem predicția
            Tudor_Coborzan_Lab4_M.DurationPredictionModel.ModelOutput result = predEngine.Predict(input);

            // 4. Salvăm rezultatul în ViewBag (Score = timpul estimat în secunde)
            ViewBag.Duration = result.Score;

            return View(input);
        }

        [HttpGet]
        public async Task<IActionResult> History()
        {
            var history = await _context.PredictionHistories
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
            return View(history);
        }

    }
}
