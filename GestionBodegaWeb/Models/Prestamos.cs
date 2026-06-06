using System.ComponentModel.DataAnnotations;

namespace GestionBodegaWeb.Models
{
    public class Prestamo
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del solicitante es obligatorio.")]
        public string NombreSolicitante { get; set; } = string.Empty;

        public int ProveedorId { get; set; }

        public int HerramientaId { get; set; }

        public Herramienta? Herramienta { get; set; }

        [DataType(DataType.Date)]
        public DateTime FechaPrestamo { get; set; }

        [DataType(DataType.Date)]
        public DateTime FechaDevolucion { get; set; }

        public string Estado { get; set; } = "Prestado";
    }
}