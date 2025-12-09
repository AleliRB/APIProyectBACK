namespace APIProyect.DTOs.Proveedor
{
    public class ProveedorDTO
    {
        public int Id { get; set; }
        public string RazonSocial { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
        public int Telefono { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public int TotalProductos { get; set; }
        public List<int> Productos { get; set; } = new List<int>(); 
        public List<string> NombresProductos { get; set; } = new List<string>(); 
    }
}
