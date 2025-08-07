using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CareReportManager.Models;

namespace CareReportManager.Controllers
{
    public class ReportController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Report/Create
        public async Task<IActionResult> Create(int? patientId)
        {
            await PopulatePatientsList(patientId);
            
            var careReport = new CareReport();
            if (patientId.HasValue)
            {
                careReport.PatientId = patientId.Value;
            }
            
            return View(careReport);
        }

        // POST: Report/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PatientId,ReportDate,CaregiverName,MorningCare,AfternoonCare,EveningCare,MedicationsGiven,MealsProvided,PhysicalCondition,MentalState,SpecialNotes,Incidents,VitalSigns")] CareReport careReport)
        {
            if (ModelState.IsValid)
            {
                careReport.CreatedAt = DateTime.Now;
                _context.Add(careReport);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Care report created successfully!";
                return RedirectToAction("PatientReports", new { patientId = careReport.PatientId });
            }
            
            await PopulatePatientsList(careReport.PatientId);
            return View(careReport);
        }

        // GET: Report/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var careReport = await _context.CareReports.FindAsync(id);
            if (careReport == null)
            {
                return NotFound();
            }
            
            await PopulatePatientsList(careReport.PatientId);
            return View(careReport);
        }

        // POST: Report/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,PatientId,ReportDate,CaregiverName,MorningCare,AfternoonCare,EveningCare,MedicationsGiven,MealsProvided,PhysicalCondition,MentalState,SpecialNotes,Incidents,VitalSigns,CreatedAt")] CareReport careReport)
        {
            if (id != careReport.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    careReport.UpdatedAt = DateTime.Now;
                    _context.Update(careReport);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Care report updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CareReportExists(careReport.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction("PatientReports", new { patientId = careReport.PatientId });
            }
            
            await PopulatePatientsList(careReport.PatientId);
            return View(careReport);
        }

        // GET: Report/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var careReport = await _context.CareReports
                .Include(c => c.Patient)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (careReport == null)
            {
                return NotFound();
            }

            return View(careReport);
        }

        // POST: Report/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var careReport = await _context.CareReports.FindAsync(id);
            if (careReport != null)
            {
                var patientId = careReport.PatientId;
                _context.CareReports.Remove(careReport);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Care report deleted successfully!";
                return RedirectToAction("PatientReports", new { patientId = patientId });
            }

            return RedirectToAction("Index", "Patient");
        }

        // GET: Report/PatientReports/5
        public async Task<IActionResult> PatientReports(int? patientId)
        {
            if (patientId == null)
            {
                return NotFound();
            }

            var patient = await _context.Patients
                .Include(p => p.CareReports.OrderByDescending(r => r.ReportDate))
                .FirstOrDefaultAsync(p => p.Id == patientId);

            if (patient == null)
            {
                return NotFound();
            }

            ViewBag.Patient = patient;
            return View(patient.CareReports);
        }

        // GET: Report/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var careReport = await _context.CareReports
                .Include(c => c.Patient)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (careReport == null)
            {
                return NotFound();
            }

            return View(careReport);
        }

        private async Task PopulatePatientsList(int? selectedPatientId = null)
        {
            var patients = await _context.Patients
                .OrderBy(p => p.LastName)
                .ThenBy(p => p.FirstName)
                .Select(p => new { p.Id, FullName = p.FirstName + " " + p.LastName })
                .ToListAsync();

            ViewBag.PatientId = new SelectList(patients, "Id", "FullName", selectedPatientId);
        }

        private bool CareReportExists(int id)
        {
            return _context.CareReports.Any(e => e.Id == id);
        }
    }
}
