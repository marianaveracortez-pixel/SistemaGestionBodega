using Microsoft.AspNetCore.Mvc.Rendering;
using GestionBodegaWeb.Models;

namespace GestionBodegaWeb.ViewModels
{
    public class MaterialViewModel
    {
        public List<Material> Materiales { get; set; } = [];

        public Material Material { get; set; } = new Material();

        public List<SelectListItem> Proveedores { get; set; } = [];
    }
}
