using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PrimeVideoApp.Data;
using PrimeVideoApp.Models;

namespace PrimeVideoApp.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class ReportesController : Controller
    {
        private readonly PrimeVideoDbContext _context;

        public ReportesController(PrimeVideoDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // ── Reporte A: Distribución por tipo de contenido ──
            // Operadores LINQ: GroupBy, Select, OrderByDescending
            var distribucion = await _context.Contents
                .GroupBy(c => c.ContentType)
                .Select(g => new
                {
                    Tipo = g.Key,
                    Cantidad = g.Count()
                })
                .OrderByDescending(x => x.Cantidad)
                .ToListAsync();

            // ── Reporte B: Top 5 años con más contenido ──
            // Operadores LINQ: Where, GroupBy, Select, OrderByDescending, Take
            var topAnios = await _context.Contents
                .Where(c => c.ReleaseYear != null)
                .GroupBy(c => c.ReleaseYear)
                .Select(g => new
                {
                    Anio = g.Key,
                    Cantidad = g.Count()
                })
                .OrderByDescending(x => x.Cantidad)
                .Take(5)
                .ToListAsync();

            ViewBag.Distribucion = distribucion;
            ViewBag.TopAnios = topAnios;

            return View();
        }
    }
}
