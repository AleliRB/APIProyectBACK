namespace APIProyect.DTOs.Salida
{
    public class SalidaDTO
    {
        public int IdSalida { get; set; }
        public string DestinoSalida { get; set; } = string.Empty;
        public DateTime FechaSalida { get; set; }
        public string EmpleadoNombre { get; set; } = string.Empty;
        public int IdEmp { get; set; }
        public List<DetalleSalidaDTO> DetallesSalidas { get; set; } = new List<DetalleSalidaDTO>();
    }
}
