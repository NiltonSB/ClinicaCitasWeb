using ClinicaCitasWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ClinicaCitasWeb.Controllers
{
    public class CitasController : Controller
    {
        private readonly ClinicaContext _context;

        public CitasController(ClinicaContext context)
        {
            _context = context;
        }

        // -------------------- LISTAR CITAS --------------------
        public async Task<IActionResult> Index()
        {
            var citas = await _context.Citas
                .Include(c => c.Paciente)
                .Include(c => c.Medico)
                .ToListAsync();

            return View(citas);
        }

        // -------------------- CREAR CITA (GET) --------------------
        public IActionResult Create()
        {
            ViewData["Pacientes"] = new SelectList(_context.Pacientes, "Id", "Nombre");
            ViewData["Medicos"] = new SelectList(_context.Medicos, "Id", "Nombre");

            return View();
        }

        // -------------------- CREAR CITA (POST) --------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Cita cita)
        {
            if (ModelState.IsValid)
            {
                cita.Estado = "Programada";
                cita.Canal = "Web";

                _context.Add(cita);
                TempData["ToastMessage"] = "Cita registrada exitosamente.";
                TempData["ToastType"] = "success";

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));


            }

            ViewData["Pacientes"] = new SelectList(_context.Pacientes, "Id", "Nombre", cita.PacienteId);
            ViewData["Medicos"] = new SelectList(_context.Medicos, "Id", "Nombre", cita.MedicoId);

            return View(cita);
        }

        // -------------------- CONFIRMAR CITA --------------------
        public async Task<IActionResult> Confirmar(int id)
        {
            var cita = await _context.Citas.FindAsync(id);
            if (cita == null)
                return NotFound();

            cita.Estado = "Confirmada";
            TempData["ToastMessage"] = "Cita confirmada correctamente.";
            TempData["ToastType"] = "success";


            _context.Update(cita);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // -------------------- CANCELAR CITA --------------------
        public async Task<IActionResult> Cancelar(int id)
        {
            var cita = await _context.Citas.FindAsync(id);
            if (cita == null)
                return NotFound();

            cita.Estado = "Cancelada";
            TempData["ToastMessage"] = "La cita fue cancelada.";
            TempData["ToastType"] = "danger";

            _context.Update(cita);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // -------------------- REPROGRAMAR CITA (GET) --------------------
        public async Task<IActionResult> Reprogramar(int id)
        {
            var cita = await _context.Citas.FindAsync(id);
            if (cita == null)
                return NotFound();

            return View(cita);
        }

        // -------------------- REPROGRAMAR CITA (POST) --------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reprogramar(int id, DateTime nuevaFechaHora)
        {
            var cita = await _context.Citas.FindAsync(id);

            if (cita == null)
                return NotFound();

            cita.FechaHora = nuevaFechaHora;
            cita.Estado = "Reprogramada";

            _context.Update(cita);
            await _context.SaveChangesAsync();
            TempData["ToastMessage"] = "La cita fue reprogramada correctamente.";
            TempData["ToastType"] = "warning";

            return RedirectToAction(nameof(Index));
        }

        // -------------------- DETALLES --------------------
        public async Task<IActionResult> Details(int id)
        {
            var cita = await _context.Citas
                .Include(c => c.Paciente)
                .Include(c => c.Medico)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (cita == null)
                return NotFound();

            return View(cita);
        }
    }
}
