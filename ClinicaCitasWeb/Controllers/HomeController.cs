using System.Diagnostics;
using ClinicaCitasWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClinicaCitasWeb.Controllers
{
    public class HomeController : Controller
    {
        private readonly ClinicaContext _context;
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger, ClinicaContext context)
        {
            _logger = logger;
            _context = context;   // IMPORTANTE
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        // ===================== DASHBOARD =====================

        public async Task<IActionResult> Dashboard()
        {
            var totalPacientes = await _context.Pacientes.CountAsync();
            var totalMedicos = await _context.Medicos.CountAsync();
            var totalCitas = await _context.Citas.CountAsync();
            var citasHoy = await _context.Citas
                .Where(c => c.FechaHora.Date == DateTime.Now.Date)
                .CountAsync();

            var estados = await _context.Citas
                .GroupBy(c => c.Estado)
                .Select(g => new { Estado = g.Key, Total = g.Count() })
                .ToListAsync();

            ViewBag.Estados = estados;

            ViewBag.TotalPacientes = totalPacientes;
            ViewBag.TotalMedicos = totalMedicos;
            ViewBag.TotalCitas = totalCitas;
            ViewBag.CitasHoy = citasHoy;

            return View();
        }
    }
}
