using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MedClinic.Data;
using MedClinic.Models;

namespace MedClinic.Controllers
{
    public class InsurancePredictionsController : Controller
    {
        private readonly MedClinicContext _context;

        public InsurancePredictionsController(MedClinicContext context)
        {
            _context = context;
        }

        // GET: InsurancePredictions
        public async Task<IActionResult> Index()
        {
            return View(await _context.InsurancePrediction.ToListAsync());
        }

        // GET: InsurancePredictions/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var insurancePrediction = await _context.InsurancePrediction
                .FirstOrDefaultAsync(m => m.ID == id);
            if (insurancePrediction == null)
            {
                return NotFound();
            }

            return View(insurancePrediction);
        }

        // GET: InsurancePredictions/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: InsurancePredictions/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ID,Age,BMI,Smoker,PredictedCost,PredictionDate")] InsurancePrediction insurancePrediction)
        {
            if (ModelState.IsValid)
            {
                _context.Add(insurancePrediction);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(insurancePrediction);
        }

        // GET: InsurancePredictions/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var insurancePrediction = await _context.InsurancePrediction.FindAsync(id);
            if (insurancePrediction == null)
            {
                return NotFound();
            }
            return View(insurancePrediction);
        }

        // POST: InsurancePredictions/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ID,Age,BMI,Smoker,PredictedCost,PredictionDate")] InsurancePrediction insurancePrediction)
        {
            if (id != insurancePrediction.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(insurancePrediction);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!InsurancePredictionExists(insurancePrediction.ID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(insurancePrediction);
        }

        // GET: InsurancePredictions/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var insurancePrediction = await _context.InsurancePrediction
                .FirstOrDefaultAsync(m => m.ID == id);
            if (insurancePrediction == null)
            {
                return NotFound();
            }

            return View(insurancePrediction);
        }

        // POST: InsurancePredictions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var insurancePrediction = await _context.InsurancePrediction.FindAsync(id);
            if (insurancePrediction != null)
            {
                _context.InsurancePrediction.Remove(insurancePrediction);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool InsurancePredictionExists(int id)
        {
            return _context.InsurancePrediction.Any(e => e.ID == id);
        }
    }
}
