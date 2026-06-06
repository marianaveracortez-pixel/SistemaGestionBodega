using Microsoft.AspNetCore.Mvc;
using GestionBodegaWeb.Data;
using GestionBodegaWeb.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GestionBodegaWeb.ViewModels;

namespace GestionBodegaWeb.Controllers
{
    public class PrestamosController : Controller
    {
        private readonly AppDbContext _context;

        public PrestamosController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var vm = ConstruirViewModel();
            return View(vm);
        }

        [HttpGet]
        public JsonResult ObtenerHerramientasPorProveedor(int proveedorId)
        {
            var herramientas = _context.Herramientas
                .Where(h => h.ProveedorId == proveedorId && h.Stock > 0)
                .Select(h => new
                {
                    id = h.Id,
                    nombre = h.Nombre
                })
                .ToList();

            return Json(herramientas);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Crear(PrestamoViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                var viewModel = ConstruirViewModel();
                viewModel.NuevoPrestamo = vm.NuevoPrestamo;
                ViewBag.AbrirModalCrear = true;
                return View("Index", viewModel);
            }

            var herramienta = _context.Herramientas
                .FirstOrDefault(h => h.Id == vm.NuevoPrestamo.HerramientaId);

            if (herramienta == null)
            {
                var viewModel = ConstruirViewModel();
                viewModel.NuevoPrestamo = vm.NuevoPrestamo;
                ViewBag.AbrirModalCrear = true;
                TempData["Error"] = "La herramienta seleccionada no existe.";
                return View("Index", viewModel);
            }

            if (herramienta.Stock <= 0)
            {
                var viewModel = ConstruirViewModel();
                viewModel.NuevoPrestamo = vm.NuevoPrestamo;
                ViewBag.AbrirModalCrear = true;
                TempData["Error"] = "La herramienta no tiene stock disponible.";
                return View("Index", viewModel);
            }

            var prestamo = new Prestamo
            {
                NombreSolicitante = vm.NuevoPrestamo.NombreSolicitante,
                HerramientaId = vm.NuevoPrestamo.HerramientaId,
                FechaPrestamo = vm.NuevoPrestamo.FechaPrestamo,
                FechaDevolucion = vm.NuevoPrestamo.FechaDevolucion,
                Estado = "Prestado"
            };

            herramienta.Stock--;

            _context.Prestamos.Add(prestamo);
            _context.SaveChanges();

            TempData["Ok"] = "Préstamo guardado correctamente.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Editar(Prestamo model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "No se pudo editar el préstamo.";
                return RedirectToAction("Index");
            }

            var prestamoDb = _context.Prestamos
                .FirstOrDefault(p => p.Id == model.Id);

            if (prestamoDb == null)
            {
                TempData["Error"] = "El préstamo no existe.";
                return RedirectToAction("Index");
            }

            prestamoDb.NombreSolicitante = model.NombreSolicitante;
            prestamoDb.FechaPrestamo = model.FechaPrestamo;
            prestamoDb.FechaDevolucion = model.FechaDevolucion;

            _context.SaveChanges();

            TempData["Ok"] = "Préstamo editado correctamente.";
            return RedirectToAction("Index");
        }
        public IActionResult Eliminar(int id)
        {
            var prestamo = _context.Prestamos.FirstOrDefault(p => p.Id == id);

            if (prestamo != null)
            {
                if (prestamo.Estado == "Prestado")
                {
                    var herramienta = _context.Herramientas
                        .FirstOrDefault(h => h.Id == prestamo.HerramientaId);

                    if (herramienta != null)
                    {
                        herramienta.Stock++;
                    }
                }

                _context.Prestamos.Remove(prestamo);
                _context.SaveChanges();

                TempData["Ok"] = "Préstamo eliminado correctamente.";
            }
            else
            {
                TempData["Error"] = "No se encontró el préstamo a eliminar.";
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult MarcarDevuelto(int id)
        {
            var prestamo = _context.Prestamos.FirstOrDefault(p => p.Id == id);

            if (prestamo != null && prestamo.Estado != "Devuelto")
            {
                prestamo.Estado = "Devuelto";

                var herramienta = _context.Herramientas
                    .FirstOrDefault(h => h.Id == prestamo.HerramientaId);

                if (herramienta != null)
                {
                    herramienta.Stock++;
                }

                _context.SaveChanges();
                TempData["Ok"] = "Préstamo devuelto correctamente.";
            }
            else
            {
                TempData["Error"] = "No se pudo devolver el préstamo.";
            }

            return RedirectToAction("Index");
        }

        private PrestamoViewModel ConstruirViewModel()
        {
            return new PrestamoViewModel
            {
                Prestamos = _context.Prestamos
                    .Include(p => p.Herramienta)
                    .ThenInclude(h => h.Proveedor)
                    .ToList(),

                NuevoPrestamo = new Prestamo
                {
                    Estado = "Prestado"
                },

                Proveedores = _context.Proveedores
                    .Select(p => new SelectListItem
                    {
                        Value = p.Id.ToString(),
                        Text = p.Empresa
                    })
                    .ToList(),

                Herramientas = new List<Herramienta>()
            };
        }
    }
}