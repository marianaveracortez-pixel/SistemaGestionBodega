using Microsoft.AspNetCore.Mvc;
using GestionBodegaWeb.Models;
using GestionBodegaWeb.Data;
using GestionBodegaWeb.ViewModels;

namespace GestionBodegaWeb.Controllers
{
    public class ProveedoresController : Controller
    {
        private readonly AppDbContext _context;

        public ProveedoresController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string? buscar)
        {
            if (HttpContext.Session.GetString("usuario") == null)
            {
                return RedirectToAction("Index", "Login");
            }

            var vm = ConstruirViewModel(buscar);
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Crear(ProveedorViewModel vm)
        {
            if (HttpContext.Session.GetString("usuario") == null)
            {
                return RedirectToAction("Index", "Login");
            }

            if (!TryValidateModel(vm.NuevoProveedor, nameof(vm.NuevoProveedor)))
            {
                var viewModel = ConstruirViewModel(vm.Buscar);
                viewModel.NuevoProveedor = vm.NuevoProveedor;
                ViewBag.AbrirModalCrear = true;
                return View("Index", viewModel);
            }

            _context.Proveedores.Add(vm.NuevoProveedor);
            _context.SaveChanges();

            TempData["Success"] = "Proveedor creado correctamente.";
            return RedirectToAction("Index", new { buscar = vm.Buscar });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Editar(ProveedorViewModel vm)
        {
            if (HttpContext.Session.GetString("usuario") == null)
            {
                return RedirectToAction("Index", "Login");
            }

            var proveedor = vm.ProveedoresEditar.FirstOrDefault();

            if (proveedor == null)
            {
                TempData["Error"] = "No se recibieron datos para editar.";
                return RedirectToAction("Index", new { buscar = vm.Buscar });
            }

            ModelState.Clear();

            if (!TryValidateModel(proveedor, "ProveedoresEditar[0]"))
            {
                var viewModel = ConstruirViewModel(vm.Buscar);

                var item = viewModel.ProveedoresEditar.FirstOrDefault(p => p.Id == proveedor.Id);
                if (item != null)
                {
                    item.Nombre = proveedor.Nombre;
                    item.Empresa = proveedor.Empresa;
                    item.Rut = proveedor.Rut;
                    item.Telefono = proveedor.Telefono;
                    item.Correo = proveedor.Correo;
                }

                viewModel.Buscar = vm.Buscar;
                ViewBag.ModalEditarId = proveedor.Id;

                return View("Index", viewModel);
            }

            var proveedorDb = _context.Proveedores.FirstOrDefault(p => p.Id == proveedor.Id);

            if (proveedorDb == null)
            {
                TempData["Error"] = "El proveedor no fue encontrado.";
                return RedirectToAction("Index", new { buscar = vm.Buscar });
            }

            proveedorDb.Nombre = proveedor.Nombre;
            proveedorDb.Empresa = proveedor.Empresa;
            proveedorDb.Rut = proveedor.Rut;
            proveedorDb.Telefono = proveedor.Telefono;
            proveedorDb.Correo = proveedor.Correo;

            _context.SaveChanges();

            TempData["Success"] = "Proveedor actualizado correctamente.";
            return RedirectToAction("Index", new { buscar = vm.Buscar });
        }

        public IActionResult Eliminar(int id, string? buscar)
        {
            if (HttpContext.Session.GetString("usuario") == null)
            {
                return RedirectToAction("Index", "Login");
            }

            var proveedor = _context.Proveedores.FirstOrDefault(p => p.Id == id);

            if (proveedor != null)
            {
                _context.Proveedores.Remove(proveedor);
                _context.SaveChanges();
                TempData["Success"] = "Proveedor eliminado correctamente.";
            }
            else
            {
                TempData["Error"] = "El proveedor no existe.";
            }

            return RedirectToAction("Index", new { buscar });
        }

        private ProveedorViewModel ConstruirViewModel(string? buscar = null)
        {
            var proveedoresQuery = _context.Proveedores.AsQueryable();

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                buscar = buscar.Trim();

                proveedoresQuery = proveedoresQuery.Where(p =>
                    p.Nombre.Contains(buscar) ||
                    p.Empresa.Contains(buscar) ||
                    p.Rut.Contains(buscar) ||
                    p.Telefono.Contains(buscar) ||
                    p.Correo.Contains(buscar));
            }

            var proveedores = proveedoresQuery.ToList();

            return new ProveedorViewModel
            {
                Proveedores = proveedores,
                ProveedoresEditar = proveedores.Select(p => new Proveedor
                {
                    Id = p.Id,
                    Nombre = p.Nombre,
                    Empresa = p.Empresa,
                    Rut = p.Rut,
                    Telefono = p.Telefono,
                    Correo = p.Correo
                }).ToList(),
                NuevoProveedor = new Proveedor(),
                Buscar = buscar
            };
        }
    }
}