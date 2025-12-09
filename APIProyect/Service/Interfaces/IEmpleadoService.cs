using APIProyect.DTOs.Empleado;

namespace APIProyect.Service.Interfaces
{
    public interface IEmpleadoService
    {
        Task<IEnumerable<EmpleadoDTO>> ObtenerTodosAsync();
        Task<EmpleadoDTO?> ObtenerPorIdAsync(int id);
        Task<EmpleadoDTO> CrearAsync(EmpleadoCreacionDTO empleadoCreacionDTO);
        Task<EmpleadoDTO> ActualizarAsync(int id, ActualizarEmpleadoDTO actualizarEmpleadoDTO);
        Task<bool> EliminarAsync(int id);
        Task<IEnumerable<EmpleadoDTO>> ObtenerEmpleadosSinUsuarioAsync();
    }
}
