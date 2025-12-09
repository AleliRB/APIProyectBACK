using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APIProyect.Entities
{
    public class Usuario
    {
        [Key]
        public int IdUser { get; set; }
        
        public required String Nombre   { get; set; }
       
        public required String ContrasenaHash { get; set; }
        
        public required String TipoUsuario { get; set; }
        public bool EstadoUser { get; set; } = true;
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
        public DateTime UltimoAcceso {get; set; } = DateTime.Now;

        // Relación 1:1 con Empleado
        public int IdEmp { get; set; }

        [ForeignKey("IdEmp")]
        public Empleado? Empleado { get; set; }
    }
}
