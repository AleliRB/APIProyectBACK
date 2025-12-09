using APIProyect.Data;
using APIProyect.DTOs.Salida;
using APIProyect.Entities;
using APIProyect.Repositories.Interfaces;
using APIProyect.Service.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace APIProyect.Service
{
    public class SalidaService : ISalidaService
    {
        private readonly IRepository<Salida> _salidaRepository;
        private readonly IRepository<DetalleSalida> _detalleSalidaRepository;
        private readonly IRepository<Empleado> _empleadoRepository;
        private readonly IRepository<Producto> _productoRepository;
        private readonly ApplicationDbContext _context;

        public SalidaService(IRepository<Salida> salidaRepository,IRepository<DetalleSalida> detalleSalidaRepository,IRepository<Empleado> empleadoRepository,IRepository<Producto> productoRepository,ApplicationDbContext context)
        {
            _salidaRepository = salidaRepository;
            _detalleSalidaRepository = detalleSalidaRepository;
            _empleadoRepository = empleadoRepository;
            _productoRepository = productoRepository;
            _context = context;
        }

        public async Task<IEnumerable<SalidaDTO>> ObtenerTodosAsync()
        {
            var salidas = await _context.Salidas
                .Include(s => s.Empleado)
                .Include(s => s.DetallesSalidas)
                    .ThenInclude(d => d.Producto)
                .ToListAsync();

            return salidas.Select(s => new SalidaDTO
            {
                IdSalida = s.IdSalida,
                DestinoSalida = s.DestinoSalida,
                FechaSalida = s.FechaSalida,
                EmpleadoNombre = s.Empleado != null ? $"{s.Empleado.Nombre} {s.Empleado.Apellido}" : "Sin empleado",
                IdEmp = s.IdEmp,
                DetallesSalidas = s.DetallesSalidas?.Select(d => new DetalleSalidaDTO
                {
                    IdSalida = d.IdSalida,
                    CodProducto = d.CodProducto,
                    StockSalida = d.StockSalida,
                    IdProducto = d.IdProducto,
                    NombreProducto = d.Producto?.Nombre ?? "Sin producto"
                }).ToList() ?? new List<DetalleSalidaDTO>()
            });
        }

        public async Task<SalidaDTO?> ObtenerPorIdAsync(int id)
        {
            var salida = await _context.Salidas
                .Include(s => s.Empleado)
                .Include(s => s.DetallesSalidas)
                    .ThenInclude(d => d.Producto)
                .FirstOrDefaultAsync(s => s.IdSalida == id);

            if (salida == null)
                return null;

            return new SalidaDTO
            {
                IdSalida = salida.IdSalida,
                DestinoSalida = salida.DestinoSalida,
                FechaSalida = salida.FechaSalida,
                EmpleadoNombre = salida.Empleado != null ? $"{salida.Empleado.Nombre} {salida.Empleado.Apellido}" : "Sin empleado",
                IdEmp = salida.IdEmp,
                DetallesSalidas = salida.DetallesSalidas?.Select(d => new DetalleSalidaDTO
                {
                    IdSalida = d.IdSalida,
                    CodProducto = d.CodProducto,
                    StockSalida = d.StockSalida,
                    IdProducto = d.IdProducto,
                    NombreProducto = d.Producto?.Nombre ?? "Sin producto"
                }).ToList() ?? new List<DetalleSalidaDTO>()
            };
        }

        public async Task<SalidaDTO> CrearAsync(SalidaCreacionDTO salidaCreacionDTO)
        {
            var empleadoExiste = await _empleadoRepository.ExisteAsync(salidaCreacionDTO.IdEmp);
            if (!empleadoExiste)
                throw new Exception("El empleado seleccionado no existe");

            // Validar que todos los productos existan y tengan stock suficiente
            foreach (var detalle in salidaCreacionDTO.DetallesSalidas)
            {
                var producto = await _context.Productos.FindAsync(detalle.IdProducto);
                if (producto == null)
                    throw new Exception($"El producto con ID {detalle.IdProducto} no existe");

                if (producto.StockActual < detalle.StockSalida)
                    throw new Exception($"Stock insuficiente para el producto {producto.Nombre}. Stock actual: {producto.StockActual}");
            }

            // Crear la salida
            var salida = new Salida
            {
                DestinoSalida = salidaCreacionDTO.DestinoSalida,
                FechaSalida = salidaCreacionDTO.FechaSalida,
                IdEmp = salidaCreacionDTO.IdEmp
            };

            var salidaCreada = await _salidaRepository.CrearAsync(salida);

            // Crear los detalles y actualizar stock
            foreach (var detalleDTO in salidaCreacionDTO.DetallesSalidas)
            {
                var detalle = new DetalleSalida
                {
                    IdSalida = salidaCreada.IdSalida,
                    CodProducto = detalleDTO.CodProducto,
                    StockSalida = detalleDTO.StockSalida,
                    IdProducto = detalleDTO.IdProducto
                };

                await _detalleSalidaRepository.CrearAsync(detalle);

                // Actualizar stock del producto
                var producto = await _context.Productos.FindAsync(detalleDTO.IdProducto);
                if (producto != null)
                {
                    producto.StockActual -= detalleDTO.StockSalida;
                    await _context.SaveChangesAsync();
                }
            }

            // Retornar la salida completa
            return (await ObtenerPorIdAsync(salidaCreada.IdSalida))!;
        }

        public async Task<SalidaDTO> ActualizarAsync(int id, ActualizarSalidaDTO actualizarSalidaDTO)
        {
            var salida = await _context.Salidas
                .Include(s => s.Empleado)
                .Include(s => s.DetallesSalidas)
                    .ThenInclude(d => d.Producto)
                .FirstOrDefaultAsync(s => s.IdSalida == id);

            if (salida == null)
                throw new Exception("Salida no encontrada");

            var empleadoExiste = await _empleadoRepository.ExisteAsync(actualizarSalidaDTO.IdEmp);
            if (!empleadoExiste)
                throw new Exception("El empleado seleccionado no existe");

            salida.DestinoSalida = actualizarSalidaDTO.DestinoSalida;
            salida.FechaSalida = actualizarSalidaDTO.FechaSalida;
            salida.IdEmp = actualizarSalidaDTO.IdEmp;

            await _salidaRepository.ActualizarAsync(salida);

            return new SalidaDTO
            {
                IdSalida = salida.IdSalida,
                DestinoSalida = salida.DestinoSalida,
                FechaSalida = salida.FechaSalida,
                EmpleadoNombre = salida.Empleado != null ? $"{salida.Empleado.Nombre} {salida.Empleado.Apellido}" : "Sin empleado",
                IdEmp = salida.IdEmp,
                DetallesSalidas = salida.DetallesSalidas?.Select(d => new DetalleSalidaDTO
                {
                    IdSalida = d.IdSalida,
                    CodProducto = d.CodProducto,
                    StockSalida = d.StockSalida,
                    IdProducto = d.IdProducto,
                    NombreProducto = d.Producto?.Nombre ?? "Sin producto"
                }).ToList() ?? new List<DetalleSalidaDTO>()
            };
        }

        public async Task<bool> EliminarAsync(int id)
        {
            var salida = await _context.Salidas
                .Include(s => s.DetallesSalidas)
                .FirstOrDefaultAsync(s => s.IdSalida == id);

            if (salida == null)
                return false;

            // Devolver el stock a los productos
            foreach (var detalle in salida.DetallesSalidas ?? new List<DetalleSalida>())
            {
                var producto = await _context.Productos.FindAsync(detalle.IdProducto);
                if (producto != null)
                {
                    producto.StockActual += detalle.StockSalida;
                    await _context.SaveChangesAsync();
                }

                await _detalleSalidaRepository.EliminarAsync(detalle.IdSalida);
            }

            return await _salidaRepository.EliminarAsync(id);
        }

        public async Task<IEnumerable<SalidaDTO>> ObtenerPorEmpleadoAsync(int idEmpleado)
        {
            var salidas = await _context.Salidas
                .Include(s => s.Empleado)
                .Include(s => s.DetallesSalidas)
                    .ThenInclude(d => d.Producto)
                .Where(s => s.IdEmp == idEmpleado)
                .ToListAsync();

            return salidas.Select(s => new SalidaDTO
            {
                IdSalida = s.IdSalida,
                DestinoSalida = s.DestinoSalida,
                FechaSalida = s.FechaSalida,
                EmpleadoNombre = s.Empleado != null ? $"{s.Empleado.Nombre} {s.Empleado.Apellido}" : "Sin empleado",
                IdEmp = s.IdEmp,
                DetallesSalidas = s.DetallesSalidas?.Select(d => new DetalleSalidaDTO
                {
                    IdSalida = d.IdSalida,
                    CodProducto = d.CodProducto,
                    StockSalida = d.StockSalida,
                    IdProducto = d.IdProducto,
                    NombreProducto = d.Producto?.Nombre ?? "Sin producto"
                }).ToList() ?? new List<DetalleSalidaDTO>()
            });
        }

        public async Task<IEnumerable<SalidaDTO>> ObtenerPorFechaAsync(DateTime fechaInicio, DateTime fechaFin)
        {
            var salidas = await _context.Salidas
                .Include(s => s.Empleado)
                .Include(s => s.DetallesSalidas)
                    .ThenInclude(d => d.Producto)
                .Where(s => s.FechaSalida >= fechaInicio && s.FechaSalida <= fechaFin)
                .ToListAsync();

            return salidas.Select(s => new SalidaDTO
            {
                IdSalida = s.IdSalida,
                DestinoSalida = s.DestinoSalida,
                FechaSalida = s.FechaSalida,
                EmpleadoNombre = s.Empleado != null ? $"{s.Empleado.Nombre} {s.Empleado.Apellido}" : "Sin empleado",
                IdEmp = s.IdEmp,
                DetallesSalidas = s.DetallesSalidas?.Select(d => new DetalleSalidaDTO
                {
                    IdSalida = d.IdSalida,
                    CodProducto = d.CodProducto,
                    StockSalida = d.StockSalida,
                    IdProducto = d.IdProducto,
                    NombreProducto = d.Producto?.Nombre ?? "Sin producto"
                }).ToList() ?? new List<DetalleSalidaDTO>()
            });
        }

    }
}
