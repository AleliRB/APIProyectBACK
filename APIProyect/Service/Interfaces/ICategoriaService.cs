using APIProyect.DTOs.Categoria;

namespace APIProyect.Service.Interfaces
{
    public interface ICategoriaService
    {
        Task<IEnumerable<CategoriaDTO>> ObtenerTodosAsync();
        Task<CategoriaDTO?> ObtenerPorIdAsync(int id);
        Task<CategoriaDTO> CrearAsync(CategoriaCreacionDTO categoriaCreacionDTO);
        Task<CategoriaDTO> ActualizarAsync(int id, ActualizarCategoriaDTO actualizarCategoriaDTO);
        Task<bool> EliminarAsync(int id);
    }
}
