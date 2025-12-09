using APIProyect.DTOs.TipoEmpleado;

namespace APIProyect.Service.Interfaces
{
    public interface ITipoEmpleadoService
    {
        Task<IEnumerable<TipoEmpleadoDTO>> ObtenerTodosAsync();
        Task<TipoEmpleadoDTO?> ObtenerPorIdAsync(int id);
        Task<TipoEmpleadoDTO> CrearAsync(TipoEmpleadoCreacionDTO tipoEmpleadoCreacionDTO);
        Task<TipoEmpleadoDTO> ActualizarAsync(int id, ActualizarTipoEmpleadoDTO actualizarTipoEmpleadoDTO);
        Task<bool> EliminarAsync(int id);
    }
}
