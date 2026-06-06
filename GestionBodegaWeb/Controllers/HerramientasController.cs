using GestionBodegaWeb.Data;
using GestionBodegaWeb.Models;
using GestionBodegaWeb.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GestionBodegaWeb.Controllers
{
    public class HerramientasController : Controller
    {
        private readonly AppDbContext _context;

        public HerramientasController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index(int? id, string? buscar)
        {
            var vm = ConstruirViewModel(id, buscar);
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Crear(HerramientasViewModel vm, int? proveedorFiltro)
        {
            vm.NuevaHerramienta.Estado = "Disponible";

            if (!ModelState.IsValid)
            {
                var viewModel = ConstruirViewModel(proveedorFiltro, vm.Buscar);
                viewModel.NuevaHerramienta = vm.NuevaHerramienta;
                ViewBag.AbrirModalCrear = true;
                return View("Index", viewModel);
            }

            _context.Herramientas.Add(vm.NuevaHerramienta);
            _context.SaveChanges();

            TempData["Success"] = "Herramienta creada correctamente.";
            return RedirectToAction("Index", new { id = proveedorFiltro });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Editar(HerramientasViewModel vm, int? proveedorFiltro)
        {
            var herramienta = vm.HerramientasEditar.FirstOrDefault();

            if (herramienta == null)
            {
                TempData["Error"] = "No se recibieron datos para editar.";
                return RedirectToAction("Index", new { id = proveedorFiltro });
            }

            if (!TryValidateModel(herramienta, "HerramientasEditar[0]"))
            {
                var viewModel = ConstruirViewModel(proveedorFiltro, vm.Buscar);

                var item = viewModel.HerramientasEditar.FirstOrDefault(h => h.Id == herramienta.Id);
                if (item != null)
                {
                    item.Nombre = herramienta.Nombre;
                    item.Stock = herramienta.Stock;
                    item.Categoria = herramienta.Categoria;
                    item.Estado = herramienta.Estado;
                    item.ProveedorId = herramienta.ProveedorId;
                }

                ViewBag.ModalEditarId = herramienta.Id;
                return View("Index", viewModel);
            }

            var herramientaDb = _context.Herramientas.FirstOrDefault(h => h.Id == herramienta.Id);

            if (herramientaDb == null)
            {
                TempData["Error"] = "La herramienta no fue encontrada.";
                return RedirectToAction("Index", new { id = proveedorFiltro });
            }

            herramientaDb.Nombre = herramienta.Nombre;
            herramientaDb.Stock = herramienta.Stock;
            herramientaDb.Categoria = herramienta.Categoria;
            herramientaDb.Estado = herramienta.Estado;
            herramientaDb.ProveedorId = herramienta.ProveedorId;

            _context.SaveChanges();

            TempData["Success"] = "Herramienta actualizada correctamente.";
            return RedirectToAction("Index", new { id = proveedorFiltro });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Eliminar(int id, int? proveedorFiltro)
        {
            var herramienta = _context.Herramientas.Find(id);

            if (herramienta == null)
            {
                TempData["Error"] = "La herramienta no existe.";
                return RedirectToAction("Index", new { id = proveedorFiltro });
            }

            _context.Herramientas.Remove(herramienta);
            _context.SaveChanges();

            TempData["Success"] = "Herramienta eliminada correctamente.";
            return RedirectToAction("Index", new { id = proveedorFiltro });
        }

        private HerramientasViewModel ConstruirViewModel(int? id, string? buscar)
        {
            var query = _context.Herramientas
                .Include(h => h.Proveedor)
                .AsQueryable();

            string? proveedorNombre = null;

            if (id.HasValue)
            {
                query = query.Where(h => h.ProveedorId == id.Value);

                proveedorNombre = _context.Proveedores
                    .Where(p => p.Id == id.Value)
                    .Select(p => p.Empresa)
                    .FirstOrDefault();
            }

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                query = query.Where(h => h.Nombre.Contains(buscar));
            }

            var herramientas = query.ToList();

            return new HerramientasViewModel
            {
                Herramientas = herramientas,
                HerramientasEditar = herramientas.Select(h => new Herramienta
                {
                    Id = h.Id,
                    Nombre = h.Nombre,
                    Stock = h.Stock,
                    Categoria = h.Categoria,
                    Estado = h.Estado,
                    ProveedorId = h.ProveedorId,
                    Proveedor = h.Proveedor
                }).ToList(),
                NuevaHerramienta = new Herramienta
                {
                    Estado = "Disponible",
                    ProveedorId = id ?? 0
                },
                Proveedores = _context.Proveedores
                    .Select(p => new SelectListItem
                    {
                        Value = p.Id.ToString(),
                        Text = p.Empresa
                    })
                    .ToList(),
                ProveedorId = id,
                ProveedorNombre = proveedorNombre,
                Buscar = buscar
            };
        }
    }
}