using APIProyect.DTOs.Proveedor;

namespace APIProyect.Service.Interfaces
{
    public interface IProveedorService
    {
        Task<IEnumerable<ProveedorDTO>> ObtenerTodosAsync();
        Task<ProveedorDTO?> ObtenerPorIdAsync(int id);
        Task<ProveedorDTO> CrearAsync(ProveedorCreacionDTO proveedorCreacionDTO);
        Task<ProveedorDTO> ActualizarAsync(int id, ActualizarProveedorDTO actualizarProveedorDTO);
        Task<bool> EliminarAsync(int id);
        Task<IEnumerable<ProveedorDTO>> ObtenerProveedoresActivosAsync();
        Task<bool> CambiarEstadoAsync(int id, string nuevoEstado);

    }
}
