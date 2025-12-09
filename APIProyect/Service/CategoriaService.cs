using APIProyect.Data;
using APIProyect.DTOs.Categoria;
using APIProyect.Entities;
using APIProyect.Repositories.Interfaces;
using APIProyect.Service.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace APIProyect.Service
{
    public class CategoriaService : ICategoriaService
    {
        private readonly IRepository<Categoria> _categoriaRepository;
        private readonly ApplicationDbContext _context;

        public CategoriaService(IRepository<Categoria> categoriaRepository,ApplicationDbContext context)
        {
            _categoriaRepository = categoriaRepository;
            _context = context;
        }

        public async Task<IEnumerable<CategoriaDTO>> ObtenerTodosAsync()
        {
            var categorias = await _context.Categorias
                .Include(c => c.Productos)
                .ToListAsync();

            return categorias.Select(c => new CategoriaDTO
            {
                IdCat = c.IdCat,
                Descripcion = c.Descripcion,
                TotalProductos = c.Productos?.Count ?? 0
            });
        }

        public async Task<CategoriaDTO?> ObtenerPorIdAsync(int id)
        {
            var categoria = await _context.Categorias
                .Include(c => c.Productos)
                .FirstOrDefaultAsync(c => c.IdCat == id);

            if (categoria == null)
                return null;

            return new CategoriaDTO
            {
                IdCat = categoria.IdCat,
                Descripcion = categoria.Descripcion,
                TotalProductos = categoria.Productos?.Count ?? 0
            };
        }

        public async Task<CategoriaDTO> CrearAsync(CategoriaCreacionDTO categoriaCreacionDTO)
        {
            var descripcionExiste = await _context.Categorias
                .AnyAsync(c => c.Descripcion == categoriaCreacionDTO.Descripcion);

            if (descripcionExiste)
                throw new Exception("Ya existe una categoría con esta descripción");

            var categoria = new Categoria
            {
                Descripcion = categoriaCreacionDTO.Descripcion
            };

            var categoriaCreada = await _categoriaRepository.CrearAsync(categoria);

            return new CategoriaDTO
            {
                IdCat = categoriaCreada.IdCat,
                Descripcion = categoriaCreada.Descripcion,
                TotalProductos = 0
            };
        }

        public async Task<CategoriaDTO> ActualizarAsync(int id, ActualizarCategoriaDTO actualizarCategoriaDTO)
        {
            var categoria = await _context.Categorias
                .Include(c => c.Productos)
                .FirstOrDefaultAsync(c => c.IdCat == id);

            if (categoria == null)
                throw new Exception("Categoría no encontrada");

            var descripcionExiste = await _context.Categorias
                .AnyAsync(c => c.Descripcion == actualizarCategoriaDTO.Descripcion && c.IdCat != id);

            if (descripcionExiste)
                throw new Exception("Ya existe una categoría con esta descripción");

            categoria.Descripcion = actualizarCategoriaDTO.Descripcion;

            await _categoriaRepository.ActualizarAsync(categoria);

            return new CategoriaDTO
            {
                IdCat = categoria.IdCat,
                Descripcion = categoria.Descripcion,
                TotalProductos = categoria.Productos?.Count ?? 0
            };
        }

        public async Task<bool> EliminarAsync(int id)
        {
            var categoriaTieneProductos = await _context.Productos
                .AnyAsync(p => p.IdCategoria == id);

            if (categoriaTieneProductos)
                throw new Exception("No se puede eliminar la categoría porque tiene productos asociados");

            return await _categoriaRepository.EliminarAsync(id);
        }
    }
}
