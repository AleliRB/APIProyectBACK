using System.ComponentModel.DataAnnotations;

namespace APIProyect.DTOs.Usuario
{
    public class UsuarioDTO
    {
        public int IdUser { get; set; }
        [Required(ErrorMessage ="El campo {0} se requiere")]
        [StringLength(100)] 
        public required String Nombre { get; set; }
        [Required(ErrorMessage ="El campo {0} se requiere")]
        [StringLength(100)]
        public required String TipoUsuario { get; set; }
        [Required(ErrorMessage ="El campo {0} se requiere")]
        public required bool EstadoUser { get; set; }
        public  required String EmpleadoNombre { get; set; }
        public DateTime FechaCreacion { get; set; }
    }
}
