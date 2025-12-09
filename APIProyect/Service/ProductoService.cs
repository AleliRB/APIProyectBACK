using APIProyect.Data;
using APIProyect.DTOs.Producto;
using APIProyect.Entities;
using APIProyect.Repositories.Interfaces;
using APIProyect.Service.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace APIProyect.Service
{
    public class ProductoService : IProductoService
    {
        private readonly IRepository<Producto> _productoRepository;
        private readonly IRepository<Categoria> _categoriaRepository;
        private readonly IRepository<Proveedor> _proveedorRepository;
        private readonly ApplicationDbContext _context;
        public ProductoService(IRepository<Producto> productoRepository,IRepository<Categoria> categoriaRepository,IRepository<Proveedor> proveedorRepository,ApplicationDbContext context)
        {
            _productoRepository = productoRepository;
            _categoriaRepository = categoriaRepository;
            _proveedorRepository = proveedorRepository;
            _context = context;
        }
        public async Task<IEnumerable<ProductoDTO>> ObtenerTodosAsync()
        {
            var productos = await _context.Productos
                .Include(p => p.Categoria)
                .Include(p => p.Proveedor)
                .ToListAsync();

            return productos.Select(p => new ProductoDTO
            {
                IdProd = p.IdProd,
                Nombre = p.Nombre,
                Ubicacion = p.Ubicacion,
                Descripcion = p.Descripcion,
                StockTotal = p.StockTotal,
                StockActual = p.StockActual,
                Categoria = p.Categoria?.Descripcion ?? "Sin categoría",
                Proveedor = p.Proveedor?.RazonSocial ?? "Sin proveedor"
            });
        }

        public async Task<ProductoDTO?> ObtenerPorIdAsync(int id)
        {
            var producto = await _context.Productos
                .Include(p => p.Categoria)
                .Include(p => p.Proveedor)
                .FirstOrDefaultAsync(p => p.IdProd == id);

            if (producto == null)
                return null;

            return new ProductoDTO
            {
                IdProd = producto.IdProd,
                Nombre = producto.Nombre,
                Ubicacion = producto.Ubicacion,
                Descripcion = producto.Descripcion,
                StockTotal = producto.StockTotal,
                StockActual = producto.StockActual,
                Categoria = producto.Categoria?.Descripcion ?? "Sin categoría",
                Proveedor = producto.Proveedor?.RazonSocial ?? "Sin proveedor"
            };
        }

        public async Task<ProductoDTO> CrearAsync(ProductoCreacionDTO productoCreacionDTO)
        {
            var categoriaExiste = await _categoriaRepository.ExisteAsync(productoCreacionDTO.IdCategoria);
            if (!categoriaExiste)
                throw new Exception("La categoría no existe");

            var proveedorExiste = await _proveedorRepository.ExisteAsync(productoCreacionDTO.IdProveedor);
            if (!proveedorExiste)
                throw new Exception("El proveedor no existe");

            var nombreExiste = await _context.Productos
                .AnyAsync(p => p.Nombre == productoCreacionDTO.Nombre);

            if (nombreExiste)
                throw new Exception("Ya existe un producto con este nombre");

            var producto = new Producto
            {
                Nombre = productoCreacionDTO.Nombre,
                Ubicacion = productoCreacionDTO.Ubicacion,
                Descripcion = productoCreacionDTO.Descripcion,
                StockTotal = productoCreacionDTO.StockTotal,
                StockActual = productoCreacionDTO.StockActual,
                IdCategoria = productoCreacionDTO.IdCategoria,
                IdProveedor = productoCreacionDTO.IdProveedor
            };

            var productoCreado = await _productoRepository.CrearAsync(producto);

            var productoConRelaciones = await _context.Productos
                .Include(p => p.Categoria)
                .Include(p => p.Proveedor)
                .FirstOrDefaultAsync(p => p.IdProd == productoCreado.IdProd);

            return new ProductoDTO
            {
                IdProd = productoConRelaciones!.IdProd,
                Nombre = productoConRelaciones.Nombre,
                Ubicacion = productoConRelaciones.Ubicacion,
                Descripcion = productoConRelaciones.Descripcion,
                StockTotal = productoConRelaciones.StockTotal,
                StockActual = productoConRelaciones.StockActual,
                Categoria = productoConRelaciones.Categoria?.Descripcion ?? "Sin categoría",
                Proveedor = productoConRelaciones.Proveedor?.RazonSocial ?? "Sin proveedor"
            };
        }

        public async Task<ProductoDTO> ActualizarAsync(int id, ActualizarProductoDTO actualizarProductoDTO)
        {
            var producto = await _context.Productos
                .Include(p => p.Categoria)
                .Include(p => p.Proveedor)
                .FirstOrDefaultAsync(p => p.IdProd == id);

            if (producto == null)
                throw new Exception("Producto no encontrado");

            var categoriaExiste = await _categoriaRepository.ExisteAsync(actualizarProductoDTO.IdCategoria);
            if (!categoriaExiste)
                throw new Exception("La categoría no existe");

            var proveedorExiste = await _proveedorRepository.ExisteAsync(actualizarProductoDTO.IdProveedor);
            if (!proveedorExiste)
                throw new Exception("El proveedor no existe");

            var nombreExiste = await _context.Productos
                .AnyAsync(p => p.Nombre == actualizarProductoDTO.Nombre && p.IdProd != id);

            if (nombreExiste)
                throw new Exception("Ya existe un producto con este nombre");

            producto.Nombre = actualizarProductoDTO.Nombre;
            producto.Ubicacion = actualizarProductoDTO.Ubicacion;
            producto.Descripcion = actualizarProductoDTO.Descripcion;
            producto.StockTotal = actualizarProductoDTO.StockTotal;
            producto.IdCategoria = actualizarProductoDTO.IdCategoria;
            producto.IdProveedor = actualizarProductoDTO.IdProveedor;

            await _productoRepository.ActualizarAsync(producto);

            return new ProductoDTO
            {
                IdProd = producto.IdProd,
                Nombre = producto.Nombre,
                Ubicacion = producto.Ubicacion,
                Descripcion = producto.Descripcion,
                StockTotal = producto.StockTotal,
                StockActual = producto.StockActual,
                Categoria = producto.Categoria?.Descripcion ?? "Sin categoría",
                Proveedor = producto.Proveedor?.RazonSocial ?? "Sin proveedor"
            };
        }

        public async Task<bool> EliminarAsync(int id)
        {
            var productoTieneMovimientos = await _context.DetallesSalidas
                .AnyAsync(d => d.IdProducto == id);

            if (productoTieneMovimientos)
                throw new Exception("No se puede eliminar el producto porque tiene movimientos de salida");

            return await _productoRepository.EliminarAsync(id);
        }

        public async Task<IEnumerable<ProductoDTO>> ObtenerPorCategoriaAsync(int idCategoria)
        {
            var productos = await _context.Productos
                .Include(p => p.Categoria)
                .Include(p => p.Proveedor)
                .Where(p => p.IdCategoria == idCategoria)
                .ToListAsync();

            return productos.Select(p => new ProductoDTO
            {
                IdProd = p.IdProd,
                Nombre = p.Nombre,
                Ubicacion = p.Ubicacion,
                Descripcion = p.Descripcion,
                StockTotal = p.StockTotal,
                StockActual = p.StockActual,
                Categoria = p.Categoria?.Descripcion ?? "Sin categoría",
                Proveedor = p.Proveedor?.RazonSocial ?? "Sin proveedor"
            });
        }

        public async Task<IEnumerable<ProductoDTO>> ObtenerPorProveedorAsync(int idProveedor)
        {
            var productos = await _context.Productos
                .Include(p => p.Categoria)
                .Include(p => p.Proveedor)
                .Where(p => p.IdProveedor == idProveedor)
                .ToListAsync();

            return productos.Select(p => new ProductoDTO
            {
                IdProd = p.IdProd,
                Nombre = p.Nombre,
                Ubicacion = p.Ubicacion,
                Descripcion = p.Descripcion,
                StockTotal = p.StockTotal,
                StockActual = p.StockActual,
                Categoria = p.Categoria?.Descripcion ?? "Sin categoría",
                Proveedor = p.Proveedor?.RazonSocial ?? "Sin proveedor"
            });
        }

        public async Task<bool> ActualizarStockAsync(int id, int cantidad)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto == null)
                return false;

            producto.StockActual = cantidad;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
