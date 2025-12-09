using System.ComponentModel.DataAnnotations;

namespace APIProyect.DTOs.Proveedor
{
    public class ProveedorCreacionDTO
    {
        [Required(ErrorMessage = "El campo {0} es requerido")]
        [StringLength(100, ErrorMessage = "La {0} no puede superar los 100 caracteres")]
        public string RazonSocial { get; set; } = string.Empty;

        [Required(ErrorMessage = "El campo {0} es requerido")]
        [StringLength(100, ErrorMessage = "La {0} no puede superar los 100 caracteres")]
        public string Direccion { get; set; } = string.Empty;

        [Required(ErrorMessage = "El campo {0} es requerido")]
        [RegularExpression(@"^\d{9}", ErrorMessage = "El {0} debe tener exactamente 9 dígitos")]
        public int Telefono { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido")]
        [EmailAddress(ErrorMessage = "Formato de email inválido")]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "El campo {0} es requerido")]
        [StringLength(20)]
        public string Estado { get; set; } = "Activo";
        // ← agregar productos
        public List<int> Productos { get; set; } = new List<int>();

    }
}
