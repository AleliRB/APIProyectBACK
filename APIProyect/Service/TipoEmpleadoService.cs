using APIProyect.Data;
using APIProyect.DTOs.TipoEmpleado;
using APIProyect.Entities;
using APIProyect.Repositories.Interfaces;
using APIProyect.Service.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace APIProyect.Service
{
    public class TipoEmpleadoService : ITipoEmpleadoService
    {
        private readonly IRepository<TipoEmpleado> _tipoEmpleadoRepository;
        private readonly ApplicationDbContext _context;

        public TipoEmpleadoService(IRepository<TipoEmpleado> tipoEmpleadoRepository, ApplicationDbContext context)
        {
            _tipoEmpleadoRepository = tipoEmpleadoRepository;
            _context = context;
        }
        public async Task<IEnumerable<TipoEmpleadoDTO>> ObtenerTodosAsync()
        {
            var tiposEmpleado = await _context.TiposEmpleados
                .Include(t => t.Empleados)
                .ToListAsync();

            return tiposEmpleado.Select(t => new TipoEmpleadoDTO
            {
                IdTipEmp = t.IdTipEmp,
                Nombre = t.Nombre,
                TotalEmpleados = t.Empleados?.Count ?? 0
            });
}

        public async Task<TipoEmpleadoDTO?> ObtenerPorIdAsync(int id)
        {
            var tipoEmpleado = await _context.TiposEmpleados
                .Include(t => t.Empleados)
                .FirstOrDefaultAsync(t => t.IdTipEmp == id);

            if (tipoEmpleado == null)
                return null;

            return new TipoEmpleadoDTO
            {
                IdTipEmp = tipoEmpleado.IdTipEmp,
                Nombre = tipoEmpleado.Nombre,
                TotalEmpleados = tipoEmpleado.Empleados?.Count ?? 0
            };
        }

        public async Task<TipoEmpleadoDTO> CrearAsync(TipoEmpleadoCreacionDTO tipoEmpleadoCreacionDTO)
        {
            var nombreExiste = await _context.TiposEmpleados
                .AnyAsync(t => t.Nombre == tipoEmpleadoCreacionDTO.Nombre);

            if (nombreExiste)
                throw new Exception("Ya existe un tipo de empleado con este nombre");

            var tipoEmpleado = new TipoEmpleado
            {
                Nombre = tipoEmpleadoCreacionDTO.Nombre
            };

            var tipoEmpleadoCreado = await _tipoEmpleadoRepository.CrearAsync(tipoEmpleado);

            return new TipoEmpleadoDTO
            {
                IdTipEmp = tipoEmpleadoCreado.IdTipEmp,
                Nombre = tipoEmpleadoCreado.Nombre,
                TotalEmpleados = 0
            };
        }

        public async Task<TipoEmpleadoDTO> ActualizarAsync(int id, ActualizarTipoEmpleadoDTO actualizarTipoEmpleadoDTO)
        {
            var tipoEmpleado = await _context.TiposEmpleados
                .Include(t => t.Empleados)
                .FirstOrDefaultAsync(t => t.IdTipEmp == id);

            if (tipoEmpleado == null)
                throw new Exception("Tipo de empleado no encontrado");

            var nombreExiste = await _context.TiposEmpleados
                .AnyAsync(t => t.Nombre == actualizarTipoEmpleadoDTO.Nombre && t.IdTipEmp != id);

            if (nombreExiste)
                throw new Exception("Ya existe un tipo de empleado con este nombre");

            tipoEmpleado.Nombre = actualizarTipoEmpleadoDTO.Nombre;

            await _tipoEmpleadoRepository.ActualizarAsync(tipoEmpleado);

            return new TipoEmpleadoDTO
            {
                IdTipEmp = tipoEmpleado.IdTipEmp,
                Nombre = tipoEmpleado.Nombre,
                TotalEmpleados = tipoEmpleado.Empleados?.Count ?? 0
            };
        }

        public async Task<bool> EliminarAsync(int id)
        {
            var tipoTieneEmpleados = await _context.Empleados
                .AnyAsync(e => e.IdTipEmp == id);

            if (tipoTieneEmpleados)
                throw new Exception("No se puede eliminar el tipo de empleado porque tiene empleados asociados");

            return await _tipoEmpleadoRepository.EliminarAsync(id);
        }



    }
}
