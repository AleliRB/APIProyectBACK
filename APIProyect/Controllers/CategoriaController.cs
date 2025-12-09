using APIProyect.DTOs.Categoria;
using APIProyect.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace APIProyect.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriaController : ControllerBase
    {
        private readonly ICategoriaService _categoriaService;

        public CategoriaController(ICategoriaService categoriaService)
        {
            _categoriaService = categoriaService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoriaDTO>>> ObtenerTodos()
        {
            try
            {
                var categorias = await _categoriaService.ObtenerTodosAsync();
                return Ok(categorias);
            }
            catch (Exception ex)
            {
                return StatusCode
                    (500, new 
                { 
                    mensaje = "Error al obtener categorías", 
                    error = ex.Message 
                });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CategoriaDTO>> ObtenerPorId(int id)
        {
            try
            {
                var categoria = await _categoriaService.ObtenerPorIdAsync(id);
                if (categoria == null)
                    return NotFound(new { mensaje = "Categoría no encontrada" });

                return Ok(categoria);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al obtener categoría", error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult<CategoriaDTO>> Crear([FromBody] CategoriaCreacionDTO categoriaCreacionDTO)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var categoria = await _categoriaService.CrearAsync(categoriaCreacionDTO);
                return CreatedAtAction(nameof(ObtenerPorId), new { id = categoria.IdCat }, categoria);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<CategoriaDTO>> Actualizar(int id, [FromBody] ActualizarCategoriaDTO actualizarCategoriaDTO)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var categoria = await _categoriaService.ActualizarAsync(id, actualizarCategoriaDTO);
                return Ok(categoria);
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
                var resultado = await _categoriaService.EliminarAsync(id);
                if (!resultado)
                    return NotFound(new { mensaje = "Categoría no encontrada" });

                return Ok(new { mensaje = "Categoría eliminada correctamente" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }



    }
}
