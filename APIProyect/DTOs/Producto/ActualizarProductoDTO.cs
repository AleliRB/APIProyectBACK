using System.ComponentModel.DataAnnotations;

namespace APIProyect.DTOs.Producto
{
    public class ActualizarProductoDTO
    {
        [Required(ErrorMessage ="El campo {0} es requerido")]
        [StringLength(100)]
        public String Nombre { get; set; }
        [Required(ErrorMessage ="El campo {0} es requerdo")]
        [StringLength(50)]
        public String Ubicacion { get; set; }
        [Required(ErrorMessage ="El campo {0} es requerido")]
        [StringLength(50)]
        public String Descripcion { get; set; }
        public int StockTotal { get; set; }
        public int IdCategoria { get; set; }
        public int IdProveedor { get; set; }
    }
}
