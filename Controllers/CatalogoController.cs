using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PrimeVideoApp.Data;
using PrimeVideoApp.Models;

namespace PrimeVideoApp.Controllers
{
    [Authorize]
    public class CatalogoController : Controller
    {
        private readonly PrimeVideoDbContext _context;

        public CatalogoController(PrimeVideoDbContext context)
        {
            _context = context;
        }

        // GET: /Catalogo
        public async Task<IActionResult> Index(string? filtroTitulo, string? filtroTipo)
        {
            var query = _context.Contents.AsQueryable();

            if (!string.IsNullOrEmpty(filtroTitulo))
                query = query.Where(c => c.Title.ToLower().Contains(filtroTitulo.ToLower()));

            if (!string.IsNullOrEmpty(filtroTipo))
                query = query.Where(c => c.ContentType == filtroTipo);

            var contenidos = await query
                .OrderBy(c => c.Title)
                .Take(200)
                .ToListAsync();

            ViewBag.FiltroTitulo = filtroTitulo;
            ViewBag.FiltroTipo = filtroTipo;
            ViewBag.TotalResultados = contenidos.Count;

            return View(contenidos);
        }

        // GET: /Catalogo/Detalle/5
        public async Task<IActionResult> Detalle(int id)
        {
            var contenido = await _context.Contents.FindAsync(id);
            if (contenido == null)
                return NotFound();

            return View(contenido);
        }
    }
}
