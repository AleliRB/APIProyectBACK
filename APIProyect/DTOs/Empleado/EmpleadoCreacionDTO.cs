using System.ComponentModel.DataAnnotations;

namespace APIProyect.DTOs.Empleado
{
    public class EmpleadoCreacionDTO
    {
        [Required(ErrorMessage ="El campo {0} se requiere")]
        [StringLength(50)]
        public required String Nombre { get; set; }
        [Required(ErrorMessage ="El campo {0} se requiere")]
        [StringLength(50)]
        public required String Apellido { get; set; }
        [Required(ErrorMessage ="El campo {0} se requiere")]
        [RegularExpression(@"^\d{8}", ErrorMessage = "El {0} debe tener exactamente 8 digitos")]
        public required int Dni {  get; set; }
        [Required(ErrorMessage ="El campo {0} se requiere")]
        [RegularExpression(@"^\d{9}", ErrorMessage = "El {0} debe tener exactamente 9 digitos")]
        public required int Telefono { get; set; }
        [Required(ErrorMessage ="El campo {0} se requiere")]
        [EmailAddress(ErrorMessage = "Formato email invalido")]
        public required String Email { get; set; }
        [Required(ErrorMessage ="El campo {0} se requiere")]
        [StringLength (50)]
        public required String Direccion { get; set; }
        public int IdTipEmp {  get; set; }
    }
}
