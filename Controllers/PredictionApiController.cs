using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.ML;
using Tudor_Coborzan_Lab4_M.Data;
using Tudor_Coborzan_Lab4_M.Models;

namespace Tudor_Coborzan_Lab4_M.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PredictionApiController : ControllerBase
    {
        private readonly AppDbContext _context;
        public PredictionApiController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PredictionHistory>>> GetPredictions()
        {
            // Returnăm lista transformată direct în JSON
            return await _context.PredictionHistories.ToListAsync();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePrediction(int id)
        {
            // Căutăm predicția în baza de date
            var prediction = await _context.PredictionHistories.FindAsync(id);

            // Dacă nu există, returnăm 404 Not Found
            if (prediction == null)
            {
                return NotFound();
            }

            // O ștergem și salvăm
            _context.PredictionHistories.Remove(prediction);
            await _context.SaveChangesAsync();

            // Returnăm 204 No Content (succes, dar nu am nimic de arătat înapoi)
            return NoContent();
        }

    }
}
