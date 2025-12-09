using System.ComponentModel.DataAnnotations;

namespace APIProyect.DTOs.Empleado
{
    public class ActualizarEmpleadoDTO
    {
        [Required(ErrorMessage ="El campo {0} es requerido")]
        [StringLength(50)]
        public required string Nombre { get; set; }
        [Required(ErrorMessage ="El campo {0} es requerido")]
        [StringLength(50)]
        public required string Apellido { get; set; }
        [Required(ErrorMessage ="El campo {0} es requerido")]
        [RegularExpression(@"^\d{8}$", ErrorMessage = "El {0} debe tener exactamente 8 digitos")]
        public required int Dni { get; set; }
        [Required(ErrorMessage ="El campo {0} es requerido")]
        [RegularExpression(@"^\d{9}$", ErrorMessage = "El {0} debe tener exactamente 9 digitos")]
        public required int Telefono { get; set; }
        [Required(ErrorMessage ="El campo {0} es requerido")]
        [EmailAddress(ErrorMessage ="Formato email invalido")]
        [StringLength(50)]
        public required  string Email { get; set; }
        [Required(ErrorMessage ="El campo {0} es requerido")]
        [StringLength(100)]
        public required string Direccion { get; set; }
        public required int IdTipEmp { get; set; }
    }
}
