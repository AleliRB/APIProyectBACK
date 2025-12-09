    using APIProyect.DTOs.Proveedor;
    using APIProyect.Service.Interfaces;
    using Microsoft.AspNetCore.Mvc;

    namespace APIProyect.Controllers
    {
        [Route("api/[controller]")]
        [ApiController]
        public class ProveedorController : ControllerBase
        {
            private readonly IProveedorService _proveedorService;

            public ProveedorController(IProveedorService proveedorService)
            {
                _proveedorService = proveedorService;
            }
            [HttpGet]
            public async Task<ActionResult<IEnumerable<ProveedorDTO>>> ObtenerTodos()
            {
                try
                {
                    var proveedores = await _proveedorService.ObtenerTodosAsync();
                    return Ok(proveedores);
                }
                catch (Exception ex)
                {
                    return StatusCode(500, new { mensaje = "Error al obtener proveedores", error = ex.Message });
                }
            }

            [HttpGet("{id}")]
            public async Task<ActionResult<ProveedorDTO>> ObtenerPorId(int id)
            {
                try
                {
                    var proveedor = await _proveedorService.ObtenerPorIdAsync(id);
                    if (proveedor == null)
                        return NotFound(new { mensaje = "Proveedor no encontrado" });

                    return Ok(proveedor);
                }
                catch (Exception ex)
                {
                    return StatusCode(500, new { mensaje = "Error al obtener proveedor", error = ex.Message });
                }
            }

            [HttpGet("activos")]
            public async Task<ActionResult<IEnumerable<ProveedorDTO>>> ObtenerProveedoresActivos()
            {
                try
                {
                    var proveedores = await _proveedorService.ObtenerProveedoresActivosAsync();
                    return Ok(proveedores);
                }
                catch (Exception ex)
                {
                    return StatusCode(500, new { mensaje = "Error al obtener proveedores", error = ex.Message });
                }
            }

            [HttpPost]
            public async Task<ActionResult<ProveedorDTO>> Crear([FromBody] ProveedorCreacionDTO proveedorCreacionDTO)
            {
                try
                {
                    if (!ModelState.IsValid)
                        return BadRequest(ModelState);

                    var proveedor = await _proveedorService.CrearAsync(proveedorCreacionDTO);
                    return CreatedAtAction(nameof(ObtenerPorId), new { id = proveedor.Id }, proveedor);
                }
                catch (Exception ex)
                {
                    return BadRequest(new { mensaje = ex.Message });
                }
            }

            [HttpPut("{id}")]
            public async Task<ActionResult<ProveedorDTO>> Actualizar(int id, [FromBody] ActualizarProveedorDTO actualizarProveedorDTO)
            {
                try
                {
                    if (!ModelState.IsValid)
                        return BadRequest(ModelState);

                    var proveedor = await _proveedorService.ActualizarAsync(id, actualizarProveedorDTO);
                    return Ok(proveedor);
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
                    var resultado = await _proveedorService.EliminarAsync(id);
                    if (!resultado)
                        return NotFound(new { mensaje = "Proveedor no encontrado" });

                    return Ok(new { mensaje = "Proveedor eliminado correctamente" });
                }
                catch (Exception ex)
                {
                    return BadRequest(new { mensaje = ex.Message });
                }
            }




        }
    }
