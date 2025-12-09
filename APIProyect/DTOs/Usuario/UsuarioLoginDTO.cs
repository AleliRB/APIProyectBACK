using System.ComponentModel.DataAnnotations;

namespace APIProyect.DTOs.Usuario
{
    public class UsuarioLoginDTO
    {
        [Required(ErrorMessage ="El campo {0} se requiere")]
        public required String Nombre { get; set; }
        [Required(ErrorMessage ="El campo {0} se requiere")]
        public required String ContrasenaHash { get; set; }
    }
}
