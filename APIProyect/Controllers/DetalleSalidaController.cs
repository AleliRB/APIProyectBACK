using APIProyect.DTOs.Salida;
using APIProyect.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace APIProyect.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DetalleSalidaController : ControllerBase
    {
        private readonly IDetalleSalidaService _detalleSalidaService;

        public DetalleSalidaController(IDetalleSalidaService detalleSalidaService)
        {
            _detalleSalidaService = detalleSalidaService;
        }

        // Obtener todos los detalles por salida
        [HttpGet("salida/{idSalida}")]
        public async Task<ActionResult<IEnumerable<DetalleSalidaDTO>>> ObtenerPorSalida(int idSalida)
        {
            try
            {
                var detalles = await _detalleSalidaService.ObtenerPorSalidaAsync(idSalida);
                return Ok(detalles);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al obtener detalles de salida", error = ex.Message });
            }
        }

        // Obtener un detalle específico (idSalida + idProducto)
        [HttpGet("{idSalida}/{idProducto}")]
        public async Task<ActionResult<DetalleSalidaDTO>> ObtenerPorId(int idSalida)
        {
            try
            {
                var detalle = await _detalleSalidaService.ObtenerPorIdAsync(idSalida);
                if (detalle == null)
                    return NotFound(new { mensaje = "Detalle de salida no encontrado" });

                return Ok(detalle);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al obtener detalle de salida", error = ex.Message });
            }
        }

        [HttpGet("producto/{idProducto}")]
        public async Task<ActionResult<IEnumerable<DetalleSalidaDTO>>> ObtenerPorProducto(int idProducto)
        {
            try
            {
                var detalles = await _detalleSalidaService.ObtenerPorProductoAsync(idProducto);
                return Ok(detalles);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al obtener detalles", error = ex.Message });
            }
        }

        [HttpPost("salida/{idSalida}")]
        public async Task<ActionResult<DetalleSalidaDTO>> Crear(int idSalida, [FromBody] DetalleSalidaCreacionDTO detalleSalidaCreacionDTO)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var detalle = await _detalleSalidaService.CrearAsync(idSalida, detalleSalidaCreacionDTO);
                return CreatedAtAction(nameof(ObtenerPorId), new { idSalida = detalle.IdSalida }, detalle);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        // Eliminar detalle (idSalida + idProducto)
        [HttpDelete("{idSalida}/{idProducto}")]
        public async Task<ActionResult> Eliminar(int idSalida)
        {
            try
            {
                var resultado = await _detalleSalidaService.EliminarAsync(idSalida);
                if (!resultado)
                    return NotFound(new { mensaje = "Detalle de salida no encontrado" });

                return Ok(new { mensaje = "Detalle de salida eliminado correctamente y stock devuelto" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }
    }
}
