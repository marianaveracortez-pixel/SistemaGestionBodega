using GestionBodegaWeb.Data;
using Microsoft.AspNetCore.Mvc;

namespace GestionBodegaWeb.Controllers
{
    public class DashboardController : Controller
    {
        private readonly AppDbContext _context;

        public DashboardController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("usuario") == null)
            {
                return RedirectToAction("Index", "Login");
            }

            ViewBag.TotalHerramientas = _context.Herramientas.Count();
            ViewBag.TotalMateriales = _context.Materiales.Count();
            ViewBag.StockBajoHerramientas = _context.Herramientas.Count(h => h.Stock < 10);
            ViewBag.StockBajoMateriales = _context.Materiales.Count(m => m.Stock < 10);
            ViewBag.PrestamosActivos = _context.Prestamos.Count(p => p.Estado == "Prestado");

            return View();
        }
    }
}