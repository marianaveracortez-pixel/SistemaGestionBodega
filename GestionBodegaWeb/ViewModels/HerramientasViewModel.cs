using Microsoft.AspNetCore.Mvc.Rendering;
using GestionBodegaWeb.Models;

namespace GestionBodegaWeb.ViewModels
{
    public class HerramientasViewModel
    {
        public List<Herramienta> Herramientas { get; set; } = new();
        public List<Herramienta> HerramientasEditar { get; set; } = new();

        public Herramienta NuevaHerramienta { get; set; } = new();

        public List<SelectListItem> Proveedores {  get; set; } = new();

        public int? ProveedorId { get; set; }
        public string? ProveedorNombre { get; set; }
        public string? Buscar {  get; set; }
    }
}
