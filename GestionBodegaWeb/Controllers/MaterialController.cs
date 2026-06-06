using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GestionBodegaWeb.Models;
using GestionBodegaWeb.Data;
using GestionBodegaWeb.ViewModels;

namespace GestionBodegaWeb.Controllers
{
    public class MaterialController : Controller
    {
        private readonly AppDbContext _context;

        public MaterialController(AppDbContext context)
        {
            _context = context;
        }

        private bool SesionActiva()
        {
            return HttpContext.Session.GetString("usuario") != null;
        }

        private MaterialViewModel CargarViewModel(string? buscar = null)
        {
            var materialesQuery = _context.Materiales
                .Include(m => m.Proveedor)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                materialesQuery = materialesQuery.Where(m =>
                    m.Nombre.Contains(buscar) ||
                    m.Categoria.Contains(buscar));
            }

            return new MaterialViewModel
            {
                Materiales = materialesQuery.ToList(),
                Material = new Material
                {
                    Estado = "Disponible"
                },
                Proveedores = _context.Proveedores
                    .Select(p => new SelectListItem
                    {
                        Value = p.Id.ToString(),
                        Text = p.Empresa
                    }).ToList()
            };
        }

        public IActionResult Index(string buscar)
        {
            if (!SesionActiva())
                return RedirectToAction("Index", "Login");

            ViewBag.Buscar = buscar;
            return View(CargarViewModel(buscar));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Crear(MaterialViewModel model)
        {
            if (!SesionActiva())
                return RedirectToAction("Index", "Login");

            if (!ModelState.IsValid)
            {
                model.Materiales = _context.Materiales
                    .Include(m => m.Proveedor)
                    .ToList();

                model.Proveedores = _context.Proveedores
                    .Select(p => new SelectListItem
                    {
                        Value = p.Id.ToString(),
                        Text = p.Empresa
                    }).ToList();

                return View("Index", model);
            }

            _context.Materiales.Add(model.Material);
            _context.SaveChanges();

            TempData["Ok"] = "Material guardado correctamente.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Editar(MaterialViewModel model)
        {
            if (!SesionActiva())
                return RedirectToAction("Index", "Login");

            if (!ModelState.IsValid)
            {
                model.Materiales = _context.Materiales
                    .Include(m => m.Proveedor)
                    .ToList();

                model.Proveedores = _context.Proveedores
                    .Select(p => new SelectListItem
                    {
                        Value = p.Id.ToString(),
                        Text = p.Empresa
                    }).ToList();

                return View("Index", model);
            }

            var existente = _context.Materiales.Find(model.Material.Id);

            if (existente == null)
            {
                TempData["Error"] = "Material no encontrado.";
                return RedirectToAction("Index");
            }

            existente.Nombre = model.Material.Nombre;
            existente.Stock = model.Material.Stock;
            existente.Categoria = model.Material.Categoria;
            existente.Estado = model.Material.Estado;
            existente.ProveedorId = model.Material.ProveedorId;

            _context.SaveChanges();

            TempData["Ok"] = "Material actualizado correctamente.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Eliminar(int id)
        {
            if (!SesionActiva())
                return RedirectToAction("Index", "Login");

            var material = _context.Materiales.Find(id);

            if (material == null)
            {
                TempData["Error"] = "No se encontró el material a eliminar.";
                return RedirectToAction("Index");
            }

            _context.Materiales.Remove(material);
            _context.SaveChanges();

            TempData["Ok"] = "Material eliminado correctamente.";
            return RedirectToAction("Index");
        }
    }
}