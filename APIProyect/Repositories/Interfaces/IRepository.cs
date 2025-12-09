namespace APIProyect.Repositories.Interfaces
{
    //<T>: Es un tipo genérico (puede ser Producto, Categoria, Cliente, etc.)
    public interface IRepository<T> where T : class
    {
        Task<IEnumerable<T>> ObtenerTodosAsync();
        Task<T?> ObtenerTodoPorIdAsync(int id);
        Task<T> CrearAsync(T entidad);
        Task<T> ActualizarAsync(T entidad);
        Task<bool> EliminarAsync(int id);
        Task<bool> ExisteAsync(int id);


    }
}
