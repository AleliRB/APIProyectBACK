using APIProyect.DTOs.Usuario;
using APIProyect.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace APIProyect.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController:ControllerBase
    {
        private readonly IUsuarioService _usuarioService;
        public UsuarioController(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UsuarioDTO>>> ObtenerTodos()
        {
            try
            {
                var usuarios = await _usuarioService.ObtenerTodasAsync();
                return Ok(usuarios);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al obtener usuarios", error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UsuarioDTO>> ObtenerPorId(int id)
        {
            try
            {
                var usuario = await _usuarioService.ObtenerPorIdAsync(id);
                if (usuario == null)
                    return NotFound(new { mensaje = "Usuario no encontrado" });

                return Ok(usuario);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al obtener usuario", error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult<UsuarioDTO>> Crear([FromBody] UsuarioCreacionDTO usuarioCreacionDTO)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var usuario = await _usuarioService.CrearAsync(usuarioCreacionDTO);
                return CreatedAtAction(nameof(ObtenerPorId), new { id = usuario.IdUser }, usuario);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<UsuarioDTO>> Actualizar(int id, [FromBody] ActualizarUsuarioDTO actualizarUsuarioDTO)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var usuario = await _usuarioService.ActualizarAsync(id, actualizarUsuarioDTO);
                return Ok(usuario);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Eliminar(int id)
        {
            try
            {
                var resultado = await _usuarioService.EliminarAsync(id);
                if (!resultado)
                    return NotFound(new { mensaje = "Usuario no encontrado" });

                return Ok(new { mensaje = "Usuario eliminado correctamente" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpPost("login")]
        public async Task<ActionResult<UsuarioDTO>> Login([FromBody] UsuarioLoginDTO loginDTO)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var usuario = await _usuarioService.LoginAsync(loginDTO);
                if (usuario == null)
                    return Unauthorized(new { mensaje = "Credenciales incorrectas" });

                return Ok(usuario);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpGet("empleado/{idEmpleado}/existe")]
        public async Task<ActionResult<bool>> ExisteUsuarioParaEmpleado(int idEmpleado)
        {
            try
            {
                var existe = await _usuarioService.ExisteUsuarioParaEmpleadoAsync(idEmpleado);
                return Ok(existe);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al verificar usuario", error = ex.Message });
            }
        }
        [HttpPatch("{id}/estado")]
        public async Task<ActionResult> CambiarEstado(int id, [FromBody] bool estado)
        {
            try
            {
                var resultado = await _usuarioService.CambiarEstadoAsync(id, estado);
                if (!resultado)
                    return NotFound(new { mensaje = "Usuario no encontrado" });

                return Ok(new { mensaje = "Estado actualizado correctamente" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }


        [HttpGet("empleado/{idEmpleado}")]
        public async Task<ActionResult<UsuarioDTO>> ObtenerPorEmpleado(int idEmpleado)
        {
            try
            {
                var usuario = await _usuarioService.ObtenerPorEmpleadoAsync(idEmpleado);
                if (usuario == null)
                    return NotFound(new { mensaje = "El empleado no tiene usuario asignado" });

                return Ok(usuario);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

    }
}
