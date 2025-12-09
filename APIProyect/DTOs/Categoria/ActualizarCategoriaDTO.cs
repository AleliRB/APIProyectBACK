using System.ComponentModel.DataAnnotations;

namespace APIProyect.DTOs.Categoria
{
    public class ActualizarCategoriaDTO
    {
        [Required(ErrorMessage = "El campo {0} es requerido")]
        [StringLength(100, ErrorMessage = "La {0} no puede superar los 100 caracteres")]
        public string Descripcion { get; set; } = string.Empty;
    }
}
