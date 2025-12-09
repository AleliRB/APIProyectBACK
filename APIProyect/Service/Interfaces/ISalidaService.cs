using APIProyect.DTOs.Salida;

namespace APIProyect.Service.Interfaces
{
    public interface ISalidaService
    {
        Task<IEnumerable<SalidaDTO>> ObtenerTodosAsync();
        Task<SalidaDTO?> ObtenerPorIdAsync(int id);
        Task<SalidaDTO> CrearAsync(SalidaCreacionDTO salidaCreacionDTO);
        Task<SalidaDTO> ActualizarAsync(int id, ActualizarSalidaDTO actualizarSalidaDTO);
        Task<bool> EliminarAsync(int id);
        Task<IEnumerable<SalidaDTO>> ObtenerPorEmpleadoAsync(int idEmpleado);
        Task<IEnumerable<SalidaDTO>> ObtenerPorFechaAsync(DateTime fechaInicio, DateTime fechaFin);

    }
}
