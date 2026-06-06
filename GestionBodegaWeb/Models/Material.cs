using System.ComponentModel.DataAnnotations;

namespace GestionBodegaWeb.Models
{
    public class Material
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [Display(Name = "Nombre")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El stock es obligatorio.")]
        [Display(Name = "Stock")]
        [Range(typeof(decimal), "0", "9999", ErrorMessage = "El stock no puede ser negativo.")]
        public decimal Stock { get; set; }

        [Required(ErrorMessage = "La categoría es obligatoria.")]
        [Display(Name = "Categoría")]
        public string Categoria { get; set; } = string.Empty;

        [Required(ErrorMessage = "El estado es obligatorio.")]
        [Display(Name = "Estado")]
        public string Estado { get; set; } = string.Empty;

        [Display(Name = "Proveedor")]
        [Range(1, int.MaxValue, ErrorMessage = "Debes seleccionar un proveedor.")]
        public int ProveedorId { get; set; }

        public Proveedor? Proveedor { get; set; }
    }
}