using APIProyect.Data;
using APIProyect.DTOs.Usuario;
using APIProyect.Entities;
using APIProyect.Repositories.Interfaces;
using APIProyect.Service.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace APIProyect.Service
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IRepository<Usuario> _usuarioRepository;
        private readonly IRepository<Empleado> _empladoRepository;
        private readonly ApplicationDbContext _context;

        public UsuarioService(

            IRepository<Usuario> usuarioRepository,
            IRepository<Empleado> empleadoRepository,
            ApplicationDbContext context)
        {
            _usuarioRepository = usuarioRepository;
            _empladoRepository = empleadoRepository;
            _context = context;

        }


        public async Task<UsuarioDTO> ActualizarAsync(int id,ActualizarUsuarioDTO actualizarUsuarioDTO)
        {
            var usuario = await _context.Usuarios
              .Include(u => u.Empleado)
              .FirstOrDefaultAsync(u => u.IdUser == id);
            if (usuario == null)
                throw new Exception("Usuario no Encontrado");
            var nombreExiste = await _context.Usuarios
                .AnyAsync(u => u.Nombre == actualizarUsuarioDTO.Nombre && u.IdUser != id);
            if (nombreExiste)
                throw new Exception("El nombre de usuario ya está en uso");
            usuario.Nombre = actualizarUsuarioDTO.Nombre;
            usuario.TipoUsuario = actualizarUsuarioDTO.TipoUsuario == 1 ? "Administrador" : "Usuario";
            usuario.EstadoUser = actualizarUsuarioDTO.EstadoUser;
            await _usuarioRepository.ActualizarAsync(usuario);
            return new UsuarioDTO
            {
                IdUser = usuario.IdUser,
                Nombre = usuario.Nombre,
                TipoUsuario = usuario.TipoUsuario,
                EstadoUser = usuario.EstadoUser,
                EmpleadoNombre = usuario.Empleado != null ? $"{usuario.Empleado.Nombre} {usuario.Empleado.Apellido}" : "Sin asignar",
                FechaCreacion = usuario.FechaCreacion,
            };
        }

        public async Task<bool> CambiarEstadoAsync(int id, bool estado)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null)
                return false;

            usuario.EstadoUser = estado;
            await _context.SaveChangesAsync();
            return true;
        }


        public async Task<UsuarioDTO> CrearAsync(UsuarioCreacionDTO usuarioCreacionDTO)
        {
            var empleadoExiste = await _empladoRepository.ExisteAsync(usuarioCreacionDTO.IdEmp);
            if (!empleadoExiste)
                throw new Exception("El empleado seleccionado no existe");

            var empleadoTieneUsuario = await _context.Usuarios
                .AnyAsync(u => u.IdEmp == usuarioCreacionDTO.IdEmp);

            if (empleadoTieneUsuario)
                throw new Exception("El empleado ya tiene un usuario asignado");

            var nombreExiste = await _context.Usuarios
                .AnyAsync(u => u.Nombre == usuarioCreacionDTO.Nombre);

            if (nombreExiste)
                throw new Exception("El nombre de usuario ya existe");

            var contrasenaHash = BCrypt.Net.BCrypt.HashPassword(usuarioCreacionDTO.ContrasenaHash);

            var usuario = new Usuario
            {
                Nombre = usuarioCreacionDTO.Nombre,
                ContrasenaHash = contrasenaHash,
                TipoUsuario = usuarioCreacionDTO.TipoUsuario,
                IdEmp = usuarioCreacionDTO.IdEmp,
                EstadoUser = true,
                FechaCreacion = DateTime.UtcNow,
                UltimoAcceso = DateTime.Now
            };

            var usuarioCreado = await _usuarioRepository.CrearAsync(usuario);

            var usuarioConEmpleado = await _context.Usuarios
                .Include(u => u.Empleado)
                .FirstOrDefaultAsync(u => u.IdUser == usuarioCreado.IdUser);

            return new UsuarioDTO
            {
                IdUser = usuarioConEmpleado!.IdUser,
                Nombre = usuarioConEmpleado.Nombre,
                TipoUsuario = usuarioConEmpleado.TipoUsuario,
                EstadoUser = usuarioConEmpleado.EstadoUser,
                EmpleadoNombre = usuarioConEmpleado.Empleado != null ?
                    $"{usuarioConEmpleado.Empleado.Nombre} {usuarioConEmpleado.Empleado.Apellido}" :
                    "Sin asignar",
                FechaCreacion = usuarioConEmpleado.FechaCreacion
            };
        }

        public async Task<bool> EliminarAsync(int id)
        {
            return await _usuarioRepository.EliminarAsync(id);
        }

        public async Task<bool> ExisteUsuarioParaEmpleadoAsync(int idEmpleado)
        {
            return await _context.Usuarios.AnyAsync(u => u.IdEmp == idEmpleado);
        }

        public async Task<UsuarioDTO?> LoginAsync(UsuarioLoginDTO loginDTO)
        {
            var usuario = await _context.Usuarios
                 .Include(u => u.Empleado)
                 .FirstOrDefaultAsync(u => u.Nombre == loginDTO.Nombre);
            if (usuario == null)   
                return null; 
            bool passwordValido= BCrypt.Net.BCrypt.Verify(loginDTO.ContrasenaHash, usuario.ContrasenaHash);
            if (!passwordValido)
                return null;
            if (!usuario.EstadoUser)
                throw new Exception("Usuario inactivo");
            usuario.UltimoAcceso = DateTime.Now;
            await _context.SaveChangesAsync();
            return new UsuarioDTO
            {
                IdUser = usuario.IdUser,
                Nombre = usuario.Nombre,
                TipoUsuario = usuario.TipoUsuario,
                EstadoUser = usuario.EstadoUser,
                EmpleadoNombre = usuario.Empleado != null ?
                    $"{usuario.Empleado.Nombre} {usuario.Empleado.Apellido}" :
                    "Sin asignar",
                FechaCreacion = usuario.FechaCreacion
            };
        }

        public async Task<UsuarioDTO?> ObtenerPorEmpleadoAsync(int idEmpleado)
        {
            var usuario = await _context.Usuarios
                .Include(u => u.Empleado)
                .FirstOrDefaultAsync(u => u.IdEmp == idEmpleado);

            if (usuario == null)
                return null;

            return new UsuarioDTO
            {
                IdUser = usuario.IdUser,
                Nombre = usuario.Nombre,
                TipoUsuario = usuario.TipoUsuario,
                EstadoUser = usuario.EstadoUser,
                EmpleadoNombre = usuario.Empleado != null
                    ? $"{usuario.Empleado.Nombre} {usuario.Empleado.Apellido}"
                    : "Sin asignar",
                FechaCreacion = usuario.FechaCreacion
            };
        }


        public async Task<UsuarioDTO?> ObtenerPorIdAsync(int id)
        {
            var usuario = await _context.Usuarios
               .Include(u => u.Empleado)
               .FirstOrDefaultAsync(u => u.IdUser == id);
            if (usuario == null)
                return null;
            return new UsuarioDTO
            {
                IdUser= usuario.IdUser,
                Nombre = usuario.Nombre,
                TipoUsuario= usuario.TipoUsuario,
                EstadoUser= usuario.EstadoUser,
                EmpleadoNombre= usuario.Empleado != null ? $"{usuario.Empleado.Nombre} {usuario.Empleado.Apellido}" : "Sin asignar",
                FechaCreacion=usuario.FechaCreacion,
            };
        }

        public async Task<IEnumerable<UsuarioDTO>> ObtenerTodasAsync()
        {
           var usuarios =await  _context.Usuarios
                .Include(u=>u.Empleado)
                .ToListAsync();
            return usuarios.Select(u => new UsuarioDTO
            {
                IdUser= u.IdUser,
                Nombre=u.Nombre,
                TipoUsuario=u.TipoUsuario,
                EstadoUser=u.EstadoUser,
                EmpleadoNombre=u.Empleado!= null? $"{u.Empleado.Nombre}{u.Empleado.Apellido}":"Sin asignar",
                FechaCreacion=u.FechaCreacion,
            });

        }
    }
}
