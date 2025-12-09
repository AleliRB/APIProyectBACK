namespace APIProyect.DTOs.Producto
{
    public class ProductoDTO
    {
        public int IdProd {  get; set; } 
        public String Nombre { get; set; } = string.Empty;
        public String Ubicacion { get; set; } = string.Empty;
        public String Descripcion { get; set; } = string.Empty;
        public int StockTotal { get; set; }
        public int StockActual  { get; set; } 
        public String Categoria { get; set; } = string.Empty;
        public String Proveedor { get; set; } = string.Empty;
    }
}
