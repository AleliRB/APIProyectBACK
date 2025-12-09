using System.ComponentModel.DataAnnotations;

namespace APIProyect.DTOs.Usuario
{
    public class ActualizarUsuarioDTO
    {
        [Required(ErrorMessage = "El nombre de usuario es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un tipo de usuario")]
        public int TipoUsuario { get; set; }

        [Required(ErrorMessage = "El estado del usuario es obligatorio")]
        public bool EstadoUser { get; set; }
    }
}
