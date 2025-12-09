using APIProyect.DTOs.Salida;

namespace APIProyect.Service.Interfaces
{
    public interface IDetalleSalidaService
    {
        Task<IEnumerable<DetalleSalidaDTO>> ObtenerPorSalidaAsync(int idSalida);
        Task<DetalleSalidaDTO?> ObtenerPorIdAsync(int idSalida);
        Task<DetalleSalidaDTO> CrearAsync(int idSalida, DetalleSalidaCreacionDTO detalleSalidaCreacionDTO);
        Task<bool> EliminarAsync(int idSalida);
        Task<IEnumerable<DetalleSalidaDTO>> ObtenerPorProductoAsync(int idProducto);

    }
}
