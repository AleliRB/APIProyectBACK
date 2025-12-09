using APIProyect.Data;
using APIProyect.DTOs.Salida;
using APIProyect.Entities;
using APIProyect.Repositories.Interfaces;
using APIProyect.Service.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace APIProyect.Service
{
    public class DetalleSalidaService : IDetalleSalidaService
    {
        private readonly IRepository<DetalleSalida> _detalleSalidaRepository;
        private readonly IRepository<Producto> _productoRepository;
        private readonly IRepository<Salida> _salidaRepository;
        private readonly ApplicationDbContext _context;

        public DetalleSalidaService(
            IRepository<DetalleSalida> detalleSalidaRepository,
            IRepository<Producto> productoRepository,
            IRepository<Salida> salidaRepository,
            ApplicationDbContext context)
        {
            _detalleSalidaRepository = detalleSalidaRepository;
            _productoRepository = productoRepository;
            _salidaRepository = salidaRepository;
            _context = context;
        }

        public async Task<IEnumerable<DetalleSalidaDTO>> ObtenerPorSalidaAsync(int idSalida)
        {
            var detalles = await _context.DetallesSalidas
                .Include(d => d.Producto)
                .Where(d => d.IdSalida == idSalida)
                .ToListAsync();

            return detalles.Select(d => new DetalleSalidaDTO
            {
                IdSalida = d.IdSalida,
                CodProducto = d.CodProducto,
                StockSalida = d.StockSalida,
                IdProducto = d.IdProducto,
                NombreProducto = d.Producto?.Nombre ?? "Sin producto"
            });
        }

        public async Task<DetalleSalidaDTO?> ObtenerPorIdAsync(int idSalida)
        {
            var detalle = await _context.DetallesSalidas
                .Include(d => d.Producto)
                .FirstOrDefaultAsync(d => d.IdSalida == idSalida);

            if (detalle == null)
                return null;

            return new DetalleSalidaDTO
            {
                IdSalida = detalle.IdSalida,
                CodProducto = detalle.CodProducto,
                StockSalida = detalle.StockSalida,
                IdProducto = detalle.IdProducto,
                NombreProducto = detalle.Producto?.Nombre ?? "Sin producto"
            };
        }

        public async Task<DetalleSalidaDTO> CrearAsync(int idSalida, DetalleSalidaCreacionDTO detalleSalidaCreacionDTO)
        {
            var salidaExiste = await _salidaRepository.ExisteAsync(idSalida);
            if (!salidaExiste)
                throw new Exception("La salida seleccionada no existe");

            var productoExiste = await _productoRepository.ExisteAsync(detalleSalidaCreacionDTO.IdProducto);
            if (!productoExiste)
                throw new Exception("El producto seleccionado no existe");

            var producto = await _context.Productos.FindAsync(detalleSalidaCreacionDTO.IdProducto);
            if (producto == null)
                throw new Exception("Producto no encontrado");

            if (producto.StockActual < detalleSalidaCreacionDTO.StockSalida)
                throw new Exception($"Stock insuficiente. Stock actual: {producto.StockActual}");

            var detalleSalida = new DetalleSalida
            {
                IdSalida = idSalida,
                CodProducto = detalleSalidaCreacionDTO.CodProducto,
                StockSalida = detalleSalidaCreacionDTO.StockSalida,
                IdProducto = detalleSalidaCreacionDTO.IdProducto
            };

            var detalleCreado = await _detalleSalidaRepository.CrearAsync(detalleSalida);

            producto.StockActual -= detalleSalidaCreacionDTO.StockSalida;
            await _context.SaveChangesAsync();

            var detalleConProducto = await _context.DetallesSalidas
                .Include(d => d.Producto)
                .FirstOrDefaultAsync(d => d.IdSalida == detalleCreado.IdSalida);

            return new DetalleSalidaDTO
            {
                IdSalida = detalleConProducto!.IdSalida,
                CodProducto = detalleConProducto.CodProducto,
                StockSalida = detalleConProducto.StockSalida,
                IdProducto = detalleConProducto.IdProducto,
                NombreProducto = detalleConProducto.Producto?.Nombre ?? "Sin producto"
            };
        }

        public async Task<bool> EliminarAsync(int idSalida)
        {
            var detalle = await _context.DetallesSalidas
                .Include(d => d.Producto)
                .FirstOrDefaultAsync(d => d.IdSalida == idSalida);

            if (detalle == null)
                return false;

           
            if (detalle.Producto != null)
            {
                detalle.Producto.StockActual += detalle.StockSalida;
                await _context.SaveChangesAsync();
            }

            return await _detalleSalidaRepository.EliminarAsync(idSalida);
        }

        public async Task<IEnumerable<DetalleSalidaDTO>> ObtenerPorProductoAsync(int idProducto)
        {
            var detalles = await _context.DetallesSalidas
                .Include(d => d.Producto)
                .Where(d => d.IdProducto == idProducto)
                .ToListAsync();

            return detalles.Select(d => new DetalleSalidaDTO
            {
                IdSalida = d.IdSalida,
                CodProducto = d.CodProducto,
                StockSalida = d.StockSalida,
                IdProducto = d.IdProducto,
                NombreProducto = d.Producto?.Nombre ?? "Sin producto"
            });
        }
    }
}
