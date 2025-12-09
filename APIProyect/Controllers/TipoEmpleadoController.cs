using APIProyect.DTOs.TipoEmpleado;
using APIProyect.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace APIProyect.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TipoEmpleadoController : ControllerBase
    {
        private readonly ITipoEmpleadoService _tipoEmpleadoService;

        public TipoEmpleadoController(ITipoEmpleadoService tipoEmpleadoService)
        {
            _tipoEmpleadoService = tipoEmpleadoService;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TipoEmpleadoDTO>>> ObtenerTodos()
        {
            try
            {
                var tiposEmpleado = await _tipoEmpleadoService.ObtenerTodosAsync();
                return Ok(tiposEmpleado);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al obtener tipos de empleado", error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TipoEmpleadoDTO>> ObtenerPorId(int id)
        {
            try
            {
                var tipoEmpleado = await _tipoEmpleadoService.ObtenerPorIdAsync(id);
                if (tipoEmpleado == null)
                    return NotFound(new { mensaje = "Tipo de empleado no encontrado" });

                return Ok(tipoEmpleado);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al obtener tipo de empleado", error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult<TipoEmpleadoDTO>> Crear([FromBody] TipoEmpleadoCreacionDTO tipoEmpleadoCreacionDTO)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var tipoEmpleado = await _tipoEmpleadoService.CrearAsync(tipoEmpleadoCreacionDTO);
                return CreatedAtAction(nameof(ObtenerPorId), new { id = tipoEmpleado.IdTipEmp }, tipoEmpleado);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<TipoEmpleadoDTO>> Actualizar(int id, [FromBody] ActualizarTipoEmpleadoDTO actualizarTipoEmpleadoDTO)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var tipoEmpleado = await _tipoEmpleadoService.ActualizarAsync(id, actualizarTipoEmpleadoDTO);
                return Ok(tipoEmpleado);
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
                var resultado = await _tipoEmpleadoService.EliminarAsync(id);
                if (!resultado)
                    return NotFound(new { mensaje = "Tipo de empleado no encontrado" });

                return Ok(new { mensaje = "Tipo de empleado eliminado correctamente" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }




    }
}
