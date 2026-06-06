using Microsoft.AspNetCore.Mvc.Rendering;
using GestionBodegaWeb.Models;

namespace GestionBodegaWeb.ViewModels
{
    public class PrestamoViewModel
    {
        public List<Prestamo> Prestamos { get; set; } = new();

        public Prestamo NuevoPrestamo { get; set; } = new();

        public List<SelectListItem> Proveedores { get; set; } = new();

        public List<Herramienta> Herramientas { get; set; } = new();
    }
}