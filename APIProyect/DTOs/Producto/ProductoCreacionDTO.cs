using System.ComponentModel.DataAnnotations;

namespace APIProyect.DTOs.Producto
{
    public class ProductoCreacionDTO
    {
        [Required(ErrorMessage ="El campo {0} se requiere")]
        [StringLength(40)]
       public String Nombre { get; set; }
        [Required(ErrorMessage ="El campo {0} se requiere")]
        [StringLength (50)]
       public String Ubicacion { get; set; }
        [Required(ErrorMessage ="El campo {0} se requiere")]
        [StringLength (50)]
       public String Descripcion { get; set; } 
       public int StockTotal { get; set; }
        public int StockActual { get; set; }
        public int IdCategoria { get; set; }
        public int IdProveedor { get; set; }
    }
}
