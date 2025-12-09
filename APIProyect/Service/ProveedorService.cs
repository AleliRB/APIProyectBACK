using APIProyect.Data;
using APIProyect.DTOs.Proveedor;
using APIProyect.Entities;
using APIProyect.Repositories.Interfaces;
using APIProyect.Service.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace APIProyect.Service
{
    public class ProveedorService : IProveedorService
    {

        private readonly IRepository<Proveedor> _proveedorRepository;
        private readonly ApplicationDbContext _context;

        public ProveedorService(IRepository<Proveedor> proveedorRepository,ApplicationDbContext context)
        {
            _proveedorRepository = proveedorRepository;
            _context = context;
        }
        public async Task<IEnumerable<ProveedorDTO>> ObtenerTodosAsync()
        {
            var proveedores = await _context.Proveedores
                .Include(p => p.Productos)
                .ToListAsync();

            return proveedores.Select(p => new ProveedorDTO
            {
                Id = p.Id,
                RazonSocial = p.RazonSocial,
                Direccion = p.Direccion,
                Telefono = p.Telefono,
                Email = p.Email,
                Estado = p.Estado,
                TotalProductos = p.Productos?.Count ?? 0,
                Productos = p.Productos?.Select(prod => prod.IdProd).ToList() ?? new List<int>(), // <-- AGREGAR
                NombresProductos = p.Productos?.Select(prod => prod.Nombre).ToList() ?? new List<string>() // <-- NUEVO
            });
        }

        public async Task<ProveedorDTO?> ObtenerPorIdAsync(int id)
        {
            var proveedor = await _context.Proveedores
                .Include(p => p.Productos)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (proveedor == null)
                return null;

            return new ProveedorDTO
            {
                Id = proveedor.Id,
                RazonSocial = proveedor.RazonSocial,
                Direccion = proveedor.Direccion,
                Telefono = proveedor.Telefono,
                Email = proveedor.Email,
                Estado = proveedor.Estado,
                TotalProductos = proveedor.Productos?.Count ?? 0,
                Productos = proveedor.Productos?.Select(prod => prod.IdProd).ToList() ?? new List<int>(),
                NombresProductos = proveedor.Productos?.Select(prod => prod.Nombre).ToList() ?? new List<string>() 
            };
        }

        public async Task<ProveedorDTO> CrearAsync(ProveedorCreacionDTO proveedorCreacionDTO)
        {
            var razonSocialExiste = await _context.Proveedores
                .AnyAsync(p => p.RazonSocial == proveedorCreacionDTO.RazonSocial);

            if (razonSocialExiste)
                throw new Exception("Ya existe un proveedor con esta razón social");

            var emailExiste = await _context.Proveedores
                .AnyAsync(p => p.Email == proveedorCreacionDTO.Email);

            if (emailExiste)
                throw new Exception("Ya existe un proveedor con este email");

            var proveedor = new Proveedor
            {
                RazonSocial = proveedorCreacionDTO.RazonSocial,
                Direccion = proveedorCreacionDTO.Direccion,
                Telefono = proveedorCreacionDTO.Telefono,
                Email = proveedorCreacionDTO.Email,
                Estado = proveedorCreacionDTO.Estado,
                Productos = await _context.Productos
            .Where(p => proveedorCreacionDTO.Productos.Contains(p.IdProd))
            .ToListAsync()
            };

            var proveedorCreado = await _proveedorRepository.CrearAsync(proveedor);

            return new ProveedorDTO
            {
                Id = proveedorCreado.Id,
                RazonSocial = proveedorCreado.RazonSocial,
                Direccion = proveedorCreado.Direccion,
                Telefono = proveedorCreado.Telefono,
                Email = proveedorCreado.Email,
                Estado = proveedorCreado.Estado,
                TotalProductos = proveedorCreado.Productos?.Count ?? 0
            };
        }
        public async Task<ProveedorDTO> ActualizarAsync(int id, ActualizarProveedorDTO actualizarProveedorDTO)
        {
            
            var proveedor = await _context.Proveedores
                .Include(p => p.Productos)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (proveedor == null)
                throw new Exception("Proveedor no encontrado");

           
            var razonSocialExiste = await _context.Proveedores
                .AnyAsync(p => p.RazonSocial == actualizarProveedorDTO.RazonSocial && p.Id != id);
            if (razonSocialExiste)
                throw new Exception("Ya existe un proveedor con esta razón social");

            var emailExiste = await _context.Proveedores
                .AnyAsync(p => p.Email == actualizarProveedorDTO.Email && p.Id != id);
            if (emailExiste)
                throw new Exception("Ya existe un proveedor con este email");

           
            proveedor.RazonSocial = actualizarProveedorDTO.RazonSocial;
            proveedor.Direccion = actualizarProveedorDTO.Direccion;
            proveedor.Telefono = actualizarProveedorDTO.Telefono;
            proveedor.Email = actualizarProveedorDTO.Email;
            proveedor.Estado = actualizarProveedorDTO.Estado;

            
            if (actualizarProveedorDTO.Productos != null)
            {
                
                var productosSeleccionados = await _context.Productos
                    .Where(p => actualizarProveedorDTO.Productos.Contains(p.IdProd))
                    .ToListAsync();

               
                proveedor.Productos = productosSeleccionados;
            }
            else
            {
                proveedor.Productos = new List<Producto>();
            }

            
            await _proveedorRepository.ActualizarAsync(proveedor);

            return new ProveedorDTO
            {
                Id = proveedor.Id,
                RazonSocial = proveedor.RazonSocial,
                Direccion = proveedor.Direccion,
                Telefono = proveedor.Telefono,
                Email = proveedor.Email,
                Estado = proveedor.Estado,
                TotalProductos = proveedor.Productos?.Count ?? 0
            };
        }

        public async Task<bool> EliminarAsync(int id)
        {
            var proveedor = await _context.Proveedores
                .Include(p => p.Productos)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (proveedor == null)
                throw new Exception("Proveedor no encontrado");

            if (proveedor.Productos != null && proveedor.Productos.Any())
                throw new Exception("No se puede eliminar el proveedor porque tiene productos asociados");

            _context.Proveedores.Remove(proveedor);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<ProveedorDTO>> ObtenerProveedoresActivosAsync()
        {
            var proveedores = await _context.Proveedores
                .Include(p => p.Productos)
                .Where(p => p.Estado == "Activo")
                .ToListAsync();

            return proveedores.Select(p => new ProveedorDTO
            {
                Id = p.Id,
                RazonSocial = p.RazonSocial,
                Direccion = p.Direccion,
                Telefono = p.Telefono,
                Email = p.Email,
                Estado = p.Estado,
                TotalProductos = p.Productos?.Count ?? 0
            });
        }
        public async Task<bool> CambiarEstadoAsync(int id, string nuevoEstado)
        {
            var proveedor = await _context.Proveedores.FindAsync(id);

            if (proveedor == null)
                return false;

            proveedor.Estado = nuevoEstado;

            await _context.SaveChangesAsync();
            return true;
        }


    }
}
