using APIProyect.DTOs.Salida;
using APIProyect.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace APIProyect.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalidaController : ControllerBase
    {
        private readonly ISalidaService _salidaService;

        public SalidaController(ISalidaService salidaService)
        {
            _salidaService = salidaService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SalidaDTO>>> ObtenerTodos()
        {
            try
            {
                var salidas = await _salidaService.ObtenerTodosAsync();
                return Ok(salidas);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al obtener salidas", error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SalidaDTO>> ObtenerPorId(int id)
        {
            try
            {
                var salida = await _salidaService.ObtenerPorIdAsync(id);
                if (salida == null)
                    return NotFound(new { mensaje = "Salida no encontrada" });

                return Ok(salida);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al obtener salida", error = ex.Message });
            }
        }

        [HttpGet("empleado/{idEmpleado}")]
        public async Task<ActionResult<IEnumerable<SalidaDTO>>> ObtenerPorEmpleado(int idEmpleado)
        {
            try
            {
                var salidas = await _salidaService.ObtenerPorEmpleadoAsync(idEmpleado);
                return Ok(salidas);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al obtener salidas", error = ex.Message });
            }
        }

        [HttpGet("fecha")]
        public async Task<ActionResult<IEnumerable<SalidaDTO>>> ObtenerPorFecha([FromQuery] DateTime fechaInicio, [FromQuery] DateTime fechaFin)
        {
            try
            {
                var salidas = await _salidaService.ObtenerPorFechaAsync(fechaInicio, fechaFin);
                return Ok(salidas);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al obtener salidas", error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult<SalidaDTO>> Crear([FromBody] SalidaCreacionDTO salidaCreacionDTO)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var salida = await _salidaService.CrearAsync(salidaCreacionDTO);
                return CreatedAtAction(nameof(ObtenerPorId), new { id = salida.IdSalida }, salida);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<SalidaDTO>> Actualizar(int id, [FromBody] ActualizarSalidaDTO actualizarSalidaDTO)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var salida = await _salidaService.ActualizarAsync(id, actualizarSalidaDTO);
                return Ok(salida);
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
                var resultado = await _salidaService.EliminarAsync(id);
                if (!resultado)
                    return NotFound(new { mensaje = "Salida no encontrada" });

                return Ok(new { mensaje = "Salida eliminada correctamente y stock devuelto a los productos" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }
    }
}
