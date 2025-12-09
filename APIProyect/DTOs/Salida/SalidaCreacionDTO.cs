using System.ComponentModel.DataAnnotations;

namespace APIProyect.DTOs.Salida
{
    public class SalidaCreacionDTO
    {
        [Required(ErrorMessage = "El campo {0} es requerido")]
        [StringLength(100, ErrorMessage = "El {0} no puede superar los 100 caracteres")]
        public string DestinoSalida { get; set; } = string.Empty;

        [Required(ErrorMessage = "El campo {0} es requerido")]
        public DateTime FechaSalida { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Debe seleccionar un empleado")]
        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un empleado válido")]
        public int IdEmp { get; set; }

        [Required(ErrorMessage = "Debe agregar al menos un detalle de salida")]
        [MinLength(1, ErrorMessage = "Debe agregar al menos un producto")]
        public List<DetalleSalidaCreacionDTO> DetallesSalidas { get; set; } = new List<DetalleSalidaCreacionDTO>();
    }
}
