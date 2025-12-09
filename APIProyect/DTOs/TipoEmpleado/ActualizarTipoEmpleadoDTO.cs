using System.ComponentModel.DataAnnotations;

namespace APIProyect.DTOs.TipoEmpleado
{
    public class ActualizarTipoEmpleadoDTO
    {
        [Required(ErrorMessage = "El campo {0} es requerido")]
        [StringLength(50, ErrorMessage = "El {0} no puede superar los 50 caracteres")]
        public string Nombre { get; set; } = string.Empty;

    }
}
