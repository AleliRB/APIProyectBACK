namespace APIProyect.DTOs.Empleado
{
    public class EmpleadoDTO
    {
        public int IdEmp {  get; set; }
        public required String Nombre { get; set; }
        public  required String Apellido { get; set; }
        public required int Dni {  get; set; }
        public required int Telefono { get; set; }   
        public required String Email { get; set; }   
        public required String Direccion { get; set; }
        public required String TipoEmpleado { get; set; }
        public bool TieneUsuario { get; set; }
        public int IdTipEmp { get; set; }
    }
}
