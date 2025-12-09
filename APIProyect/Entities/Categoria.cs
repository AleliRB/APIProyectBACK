using System.ComponentModel.DataAnnotations;

namespace APIProyect.Entities
{
    public class Categoria
    {
        [Key]
        public int IdCat { get; set; }
      
        public required String Descripcion { get; set; }

        // Relación inversa
        public ICollection<Producto>? Productos { get; set; }
    }
}
