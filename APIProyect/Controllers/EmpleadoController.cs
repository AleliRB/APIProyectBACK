using APIProyect.DTOs.Empleado;
using APIProyect.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace APIProyect.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmpleadoController : ControllerBase
    {
        private readonly IEmpleadoService _empleadoService;

        public EmpleadoController(IEmpleadoService empleadoService)
        {
            _empleadoService = empleadoService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<EmpleadoDTO>>> ObtenerTodos()
        {
            try
            {
                var empleados = await _empleadoService.ObtenerTodosAsync();
                return Ok(empleados);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al obtener empleados", error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<EmpleadoDTO>> ObtenerPorId(int id)
        {
            try
            {
                var empleado = await _empleadoService.ObtenerPorIdAsync(id);
                if (empleado == null)
                    return NotFound(new { mensaje = "Empleado no encontrado" });

                return Ok(empleado);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al obtener empleado", error = ex.Message });
            }
        }

        [HttpGet("sin-usuario")]
        public async Task<ActionResult<IEnumerable<EmpleadoDTO>>> ObtenerEmpleadosSinUsuario()
        {
            try
            {
                var empleados = await _empleadoService.ObtenerEmpleadosSinUsuarioAsync();
                return Ok(empleados);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al obtener empleados", error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult<EmpleadoDTO>> Crear([FromBody] EmpleadoCreacionDTO empleadoCreacionDTO)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var empleado = await _empleadoService.CrearAsync(empleadoCreacionDTO);
                return CreatedAtAction(nameof(ObtenerPorId), new { id = empleado.IdEmp }, empleado);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<EmpleadoDTO>> Actualizar(int id, [FromBody] ActualizarEmpleadoDTO actualizarEmpleadoDTO)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var empleado = await _empleadoService.ActualizarAsync(id, actualizarEmpleadoDTO);
                return Ok(empleado);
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
                var resultado = await _empleadoService.EliminarAsync(id);
                if (!resultado)
                    return NotFound(new { mensaje = "Empleado no encontrado" });

                return Ok(new { mensaje = "Empleado eliminado correctamente" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

    }
}
