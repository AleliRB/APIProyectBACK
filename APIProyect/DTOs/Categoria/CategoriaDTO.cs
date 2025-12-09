namespace APIProyect.DTOs.Categoria
{
    public class CategoriaDTO
    {
        public int IdCat { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public int TotalProductos { get; set; }
    }
}
