using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APIProyect.Entities
{
    public class Producto
    {
        [Key]
        public int IdProd { get; set; }
        
        public required String Nombre { get; set; }
      
        public required String Ubicacion { get; set; }
        
        public required String Descripcion { get; set; }
       
        public int StockTotal { get; set; }
        
        public int StockActual { get; set; }
        // Relación con Categoria
        public int IdCategoria { get; set; }

        [ForeignKey("IdCategoria")]
        public Categoria? Categoria { get; set; }

        // Relación con Proveedor
        public int IdProveedor { get; set; }

        [ForeignKey("IdProveedor")]
        public Proveedor? Proveedor { get; set; }

        // Relación con DetallesSalida
        public ICollection<DetalleSalida>? DetallesSalidas { get; set; }

    }
}
