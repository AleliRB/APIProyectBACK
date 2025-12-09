namespace APIProyect.DTOs.Salida
{
    public class DetalleSalidaDTO
    {
        public int IdSalida { get; set; }
        public string CodProducto { get; set; } = string.Empty;
        public int StockSalida { get; set; }
        public int IdProducto { get; set; }
        public string NombreProducto { get; set; } = string.Empty;

    }
}
