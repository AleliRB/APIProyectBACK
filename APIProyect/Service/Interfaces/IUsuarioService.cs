using APIProyect.DTOs.Usuario;

namespace APIProyect.Service.Interfaces
{
    public interface IUsuarioService
    {
        Task<IEnumerable<UsuarioDTO>> ObtenerTodasAsync();
        Task<UsuarioDTO?> ObtenerPorIdAsync(int  id);
        Task<UsuarioDTO> CrearAsync(UsuarioCreacionDTO usuarioCreacionDTO);
        Task<UsuarioDTO> ActualizarAsync(int id,ActualizarUsuarioDTO actualizarUsuarioDTO);
        Task<bool> EliminarAsync(int id);
        Task<UsuarioDTO?> LoginAsync(UsuarioLoginDTO loginDTO);
        Task<bool> ExisteUsuarioParaEmpleadoAsync(int idEmpleado);
        Task<bool> CambiarEstadoAsync(int id, bool estado);
        Task<UsuarioDTO?> ObtenerPorEmpleadoAsync(int idEmpleado);

    }
}
