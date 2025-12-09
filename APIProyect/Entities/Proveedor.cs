using System.ComponentModel.DataAnnotations;

namespace APIProyect.Entities
{
    public class Proveedor
    {
        [Key]
        public int Id { get; set; }
        
        public required String RazonSocial { get; set; }
        
        public required String Direccion { get; set; }
       
        public required int Telefono { get; set; }
        
        public required String Email { get; set; }
        
        public required String Estado { get; set; }
        // Relación inversa
        public ICollection<Producto>? Productos { get; set; }
    }
}
