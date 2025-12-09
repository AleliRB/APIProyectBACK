using System.ComponentModel.DataAnnotations;

namespace APIProyect.Entities
{
    public class TipoEmpleado
    {
        [Key]
        public int IdTipEmp {  get; set; }

       
        public required String Nombre { get; set; }


        // Relación inversa
        public ICollection<Empleado>? Empleados { get; set; }
    


}
}
