using System.Collections.Generic;
using GestionBodegaWeb.Models;

namespace GestionBodegaWeb.ViewModels
{
    public class ProveedorViewModel
    {
        public List<Proveedor> Proveedores { get; set; } = new();

        public Proveedor NuevoProveedor { get; set; } = new();

        public List<Proveedor> ProveedoresEditar { get; set; } = new();

        public string? Buscar {  get; set; }

    }
}
