using APIProyect.Data;
using APIProyect.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace APIProyect.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly ApplicationDbContext _context;
        protected readonly DbSet<T> _dbSet;
        public Repository(ApplicationDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>(); // Obtiene el DbSet dinámicamente
        }

        public async Task<T> ActualizarAsync(T entidad)
        {
            _dbSet.Update(entidad);
            await _context.SaveChangesAsync();
            return entidad;
        }

        public async Task<T> CrearAsync(T entidad)
        {
            await _dbSet.AddAsync(entidad);
            await _context.SaveChangesAsync();
            return entidad;
        }

        public async Task<bool> EliminarAsync(int id)
        {
            var entidad= await ObtenerTodoPorIdAsync(id);
            if (entidad == null)
                return false;
            _dbSet.Remove(entidad);
            await _context.SaveChangesAsync();
            return true;
            
        }

        public async Task<bool> ExisteAsync(int id)
        {
            var entidad= await ObtenerTodoPorIdAsync(id);
            return entidad != null;
        }

        public async Task<T?> ObtenerTodoPorIdAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }

        public async Task<IEnumerable<T>> ObtenerTodosAsync()
        {
            return await _dbSet.ToListAsync();
        }
    }
}
