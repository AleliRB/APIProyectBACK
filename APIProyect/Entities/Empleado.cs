using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APIProyect.Entities
{
    public class Empleado
    {
        [Key]
        public int IdEmp {  get; set; }

        
        public required String Nombre { get; set; }

       
        public required String Apellido { get;set; }

        
        public required int Dni { get; set; }

        
        public required int Telefono { get; set; }

        
        public required String Email { get; set; }

        
        public required String Direccion { get; set; }

        // Relación con TipoEmpleado
        public int IdTipEmp { get; set; }

        [ForeignKey("IdTipEmp")]
        public TipoEmpleado? TipoEmpleado { get; set; }

        // Relación 1:1 con Usuario 
        public Usuario? Usuario { get; set; }

        // Relación con Salidas 
        public ICollection<Salida>? Salidas { get; set; }


    }
}
