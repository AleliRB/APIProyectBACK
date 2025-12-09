using System.ComponentModel.DataAnnotations;

namespace APIProyect.DTOs.Usuario
{
    public class UsuarioCreacionDTO
    {
        [Required(ErrorMessage ="El {0} es requerido")]
        [StringLength(100)]
        public  String Nombre { get; set; } = null!;
        [Required(ErrorMessage ="El {0} es requerido")]
        [MinLength(6, ErrorMessage ="La constraseña debe tener al menos 6 caracteres ")]
        public  String ContrasenaHash { get; set; } = null!;
        [Required(ErrorMessage ="El {0} es requerido")]
        public String TipoUsuario { get; set; } = null!;
        [Required(ErrorMessage ="Debe seleccionar un empleado")]
        [Range(1, int.MaxValue, ErrorMessage ="Debe seleccionar un empleado v+alido")]
        public int IdEmp {  get; set; }
    }
}
