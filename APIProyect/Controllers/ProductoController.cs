using APIProyect.DTOs.Producto;
using APIProyect.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace APIProyect.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductoController : ControllerBase
    {
        private readonly IProductoService _productoService;

        public ProductoController(IProductoService productoService)
        {
            _productoService = productoService;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductoDTO>>> ObtenerTodos()
        {
            try
            {
                var productos = await _productoService.ObtenerTodosAsync();
                return Ok(productos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al obtener productos", error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductoDTO>> ObtenerPorId(int id)
        {
            try
            {
                var producto = await _productoService.ObtenerPorIdAsync(id);
                if (producto == null)
                    return NotFound(new { mensaje = "Producto no encontrado" });

                return Ok(producto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al obtener producto", error = ex.Message });
            }
        }

        [HttpGet("categoria/{idCategoria}")]
        public async Task<ActionResult<IEnumerable<ProductoDTO>>> ObtenerPorCategoria(int idCategoria)
        {
            try
            {
                var productos = await _productoService.ObtenerPorCategoriaAsync(idCategoria);
                return Ok(productos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al obtener productos", error = ex.Message });
            }
        }

        [HttpGet("proveedor/{idProveedor}")]
        public async Task<ActionResult<IEnumerable<ProductoDTO>>> ObtenerPorProveedor(int idProveedor)
        {
            try
            {
                var productos = await _productoService.ObtenerPorProveedorAsync(idProveedor);
                return Ok(productos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al obtener productos", error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult<ProductoDTO>> Crear([FromBody] ProductoCreacionDTO productoCreacionDTO)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var producto = await _productoService.CrearAsync(productoCreacionDTO);
                return CreatedAtAction(nameof(ObtenerPorId), new { id = producto.IdProd }, producto);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ProductoDTO>> Actualizar(int id, [FromBody] ActualizarProductoDTO actualizarProductoDTO)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var producto = await _productoService.ActualizarAsync(id, actualizarProductoDTO);
                return Ok(producto);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpPatch("{id}/stock")]
        public async Task<ActionResult> ActualizarStock(int id, [FromBody] int cantidad)
        {
            try
            {
                var resultado = await _productoService.ActualizarStockAsync(id, cantidad);
                if (!resultado)
                    return NotFound(new { mensaje = "Producto no encontrado" });

                return Ok(new { mensaje = "Stock actualizado correctamente" });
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
                var resultado = await _productoService.EliminarAsync(id);
                if (!resultado)
                    return NotFound(new { mensaje = "Producto no encontrado" });

                return Ok(new { mensaje = "Producto eliminado correctamente" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }



    }
}
