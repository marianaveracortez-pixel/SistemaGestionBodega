using System.ComponentModel.DataAnnotations;

namespace GestionBodegaWeb.Models
{
    public class Proveedor
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "La empresa es obligatoria")]
        public string Empresa { get; set; } = string.Empty;

        [Required(ErrorMessage = "El RUT es obligatorio")]
        [RegularExpression(@"^\d{1,2}\.\d{3}\.\d{3}-[\dkK]{1}$", ErrorMessage = "Formato de RUT inválido. Ej: 12.345.678-9")]
        public string Rut { get; set; } = string.Empty;

        [Required(ErrorMessage = "El teléfono es obligatorio")]
        [RegularExpression(@"^\+569\d{8}$", ErrorMessage = "Formato: +56912345678")]
        public string Telefono { get; set; } = string.Empty;

        [Required(ErrorMessage = "El correo es obligatorio")]
        [EmailAddress(ErrorMessage = "Correo inválido")]
        public string Correo { get; set; } = string.Empty;

        public List<Herramienta> Herramientas { get; set; } = new();

        public List<Material> Materiales { get; set; } = new();

    }
}