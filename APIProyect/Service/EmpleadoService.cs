using APIProyect.Data;
using APIProyect.DTOs.Empleado;
using APIProyect.Entities;
using APIProyect.Repositories.Interfaces;
using APIProyect.Service.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace APIProyect.Service
{
    public class EmpleadoService : IEmpleadoService
    {
        private readonly IRepository<Empleado> _empleadoRepository;
        private readonly IRepository<TipoEmpleado> _tipoEmpleadoRepository;
        private readonly ApplicationDbContext _context;

        public EmpleadoService(
            IRepository<Empleado> empleadoRepository, IRepository<TipoEmpleado> tipoEmpleadoRepository, ApplicationDbContext context)
        {
            _empleadoRepository = empleadoRepository;
            _tipoEmpleadoRepository = tipoEmpleadoRepository;
            _context = context;
        }

        public async Task<EmpleadoDTO> ActualizarAsync(int id, ActualizarEmpleadoDTO actualizarEmpleadoDTO)
        {
            var empleado = await _context.Empleados
                .Include(e => e.TipoEmpleado)
                .Include(e => e.Usuario)
                .FirstOrDefaultAsync(e => e.IdEmp == id);
            if(empleado == null) 
                throw new Exception("Empleado no encontrado");

                var tipoEmpleadoExiste = await _tipoEmpleadoRepository.ExisteAsync(actualizarEmpleadoDTO.IdTipEmp);
            if (!tipoEmpleadoExiste)
                throw new Exception("El tipo de empleado no existe");

            var dniExiste = await _context.Empleados
                .AnyAsync(e => e.Dni == actualizarEmpleadoDTO.Dni && e.IdEmp != id);

            if (dniExiste)
                throw new Exception("Ya existe un empleado con este DNI");

            var emailExiste=await _context.Empleados
                .AnyAsync(e=>e.Email==actualizarEmpleadoDTO.Email  && e.IdEmp != id);

            if (emailExiste)
                throw new Exception("Ya existe un empleado con este Email");
            empleado.Nombre = actualizarEmpleadoDTO.Nombre;
            empleado.Apellido= actualizarEmpleadoDTO.Apellido;
            empleado.Dni = actualizarEmpleadoDTO.Dni;
            empleado.Telefono=actualizarEmpleadoDTO.Telefono;
            empleado.Email= actualizarEmpleadoDTO.Email;
            empleado.Direccion = actualizarEmpleadoDTO.Direccion;
            empleado.IdTipEmp = actualizarEmpleadoDTO.IdTipEmp;
            await _empleadoRepository.ActualizarAsync(empleado);
            return new EmpleadoDTO
            {
                IdEmp = empleado.IdEmp,
                Nombre = empleado.Nombre,
                Apellido = empleado.Apellido,
                Dni = empleado.Dni,
                Telefono = empleado.Telefono,
                Email = empleado.Email,
                Direccion = empleado.Direccion,
                TipoEmpleado = empleado.TipoEmpleado?.Nombre ?? "Sin tipo",
                TieneUsuario = empleado.Usuario != null,
                IdTipEmp= empleado.IdTipEmp,
            };
        }

        public async Task<EmpleadoDTO> CrearAsync(EmpleadoCreacionDTO empleadoCreacionDTO)
        {
            var tipoEmpleadoExiste = await _tipoEmpleadoRepository.ExisteAsync(empleadoCreacionDTO.IdTipEmp);
            if (!tipoEmpleadoExiste)
                throw new Exception("El tipo de empleado no existe");

            var dniExiste = await _context.Empleados
                .AnyAsync(e => e.Dni == empleadoCreacionDTO.Dni);
            if (dniExiste)
                throw new Exception("Ya existe un empleado con este DNI");

            var emailExiste= await _context.Empleados
                .AnyAsync(e=>e.Email==empleadoCreacionDTO.Email);

            if (emailExiste)
                throw new Exception("Ya existe un empleado con este Email");

            var empleado = new Empleado
            {
                Nombre = empleadoCreacionDTO.Nombre,
                Apellido = empleadoCreacionDTO.Apellido,
                Dni = empleadoCreacionDTO.Dni,
                Telefono = empleadoCreacionDTO.Telefono,
                Email = empleadoCreacionDTO.Email,
                Direccion = empleadoCreacionDTO.Direccion,
                IdTipEmp= empleadoCreacionDTO.IdTipEmp
            };

            var empleadoCreado = await _empleadoRepository.CrearAsync(empleado);

            var empleadoConRelaciones= await _context.Empleados
                .Include(e=>e.TipoEmpleado)
                .Include(e=>e.Usuario)
                .FirstOrDefaultAsync(e=>e.IdEmp==empleadoCreado.IdEmp);

            return new EmpleadoDTO
            {
                IdEmp = empleadoConRelaciones!.IdEmp,
                Nombre = empleadoConRelaciones.Nombre,
                Apellido = empleadoConRelaciones.Apellido,
                Dni = empleadoConRelaciones.Dni,
                Telefono = empleadoConRelaciones.Telefono,
                Email = empleadoConRelaciones.Email,
                Direccion = empleadoConRelaciones.Direccion,
                TipoEmpleado = empleadoConRelaciones.TipoEmpleado?.Nombre ?? "Sin tipo",
                TieneUsuario = empleadoConRelaciones.Usuario != null,
                IdTipEmp = empleadoConRelaciones.IdTipEmp
            };


        }

        public async Task<bool> EliminarAsync(int id)
        {
            var empleadoTieneUsuario = await _context.Usuarios
                .AnyAsync(u => u.IdEmp == id);
            if (empleadoTieneUsuario)
                throw new Exception("No se puede eliminar el empleado porque tiene un usuario");
            return await _empleadoRepository.EliminarAsync(id);
        }

        public async Task<IEnumerable<EmpleadoDTO>> ObtenerEmpleadosSinUsuarioAsync()
        {
            var empleados = await _context.Empleados
                .Include(e => e.TipoEmpleado)
                .Include(e => e.Usuario)
                .Where(e => e.Usuario == null)
                .ToListAsync();

            return empleados.Select(e => new EmpleadoDTO
            {
                IdEmp = e.IdEmp,
                Nombre = e.Nombre,
                Apellido = e.Apellido,
                Dni = e.Dni,
                Telefono = e.Telefono,
                Email = e.Email,
                Direccion = e.Direccion,
                TipoEmpleado = e.TipoEmpleado?.Nombre ?? "Sin tipo",
                TieneUsuario = false,
                IdTipEmp = e.IdTipEmp
            });
        }

        public async Task<EmpleadoDTO?> ObtenerPorIdAsync(int id)
        {
            var empleado = await _context.Empleados
               .Include(e => e.TipoEmpleado)
               .Include(e => e.Usuario)
               .FirstOrDefaultAsync(e => e.IdEmp == id);

            if (empleado == null)
                return null;

            return new EmpleadoDTO
            {
                IdEmp = empleado.IdEmp,
                Nombre = empleado.Nombre,
                Apellido = empleado.Apellido,
                Dni = empleado.Dni,
                Telefono = empleado.Telefono,
                Email = empleado.Email,
                Direccion = empleado.Direccion,
                TipoEmpleado = empleado.TipoEmpleado?.Nombre ?? "Sin tipo",
                TieneUsuario = empleado.Usuario != null,
                IdTipEmp = empleado.IdTipEmp
            };
        }

        public async Task<IEnumerable<EmpleadoDTO>> ObtenerTodosAsync()
        {
            var empleados = await _context.Empleados
                .Include(e => e.TipoEmpleado)
                .Include(e => e.Usuario)
                .ToListAsync();

            return empleados.Select(e => new EmpleadoDTO
            {
                IdEmp = e.IdEmp,
                Nombre = e.Nombre,
                Apellido = e.Apellido,
                Dni = e.Dni,
                Telefono = e.Telefono,
                Email = e.Email,
                Direccion = e.Direccion,
                TipoEmpleado = e.TipoEmpleado?.Nombre ?? "Sin tipo",
                TieneUsuario = e.Usuario != null,
                IdTipEmp = e.IdTipEmp
            });
        }
    }
}
