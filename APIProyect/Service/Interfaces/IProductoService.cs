using APIProyect.DTOs.Producto;

namespace APIProyect.Service.Interfaces
{
    public interface IProductoService
    {
        Task<IEnumerable<ProductoDTO>> ObtenerTodosAsync();
        Task<ProductoDTO?> ObtenerPorIdAsync(int id);
        Task<ProductoDTO> CrearAsync(ProductoCreacionDTO productoCreacionDTO);
        Task<ProductoDTO> ActualizarAsync(int id, ActualizarProductoDTO actualizarProductoDTO);
        Task<bool> EliminarAsync(int id);
        Task<IEnumerable<ProductoDTO>> ObtenerPorCategoriaAsync(int idCategoria);
        Task<IEnumerable<ProductoDTO>> ObtenerPorProveedorAsync(int idProveedor);
        Task<bool> ActualizarStockAsync(int id, int cantidad);
    }
}
