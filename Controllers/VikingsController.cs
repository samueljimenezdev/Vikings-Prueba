using Microsoft.AspNetCore.Mvc;
using VikingsValhalla.Models;
using VikingsValhalla.Services;

namespace VikingsValhalla.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VikingsController : ControllerBase
{
    private readonly IVikingsService _service;
    private readonly ILogger<VikingsController> _logger;

    public VikingsController(IVikingsService service, ILogger<VikingsController> logger)
    {
        _service = service;
        _logger = logger;
    }

    // GET: api/vikings
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Viking>>> GetAll()
    {
        try
        {
            var vikings = await _service.GetAllVikingsAsync();
            return Ok(vikings);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener todos los vikingos");
            return StatusCode(500, "Error interno del servidor");
        }
    }

    // GET: api/vikings/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<Viking>> GetById(int id)
    {
        try
        {
            var viking = await _service.GetVikingByIdAsync(id);
            if (viking == null)
            {
                return NotFound($"Viking con ID {id} no encontrado");
            }

            if (viking.Aprobado)
            {
                _logger.LogInformation($"¡{viking.Nombre} está listo para el banquete en Valhalla!");
            }

            return Ok(viking);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error al obtener el vikingo con ID {id}");
            return StatusCode(500, "Error interno del servidor");
        }
    }

    // POST: api/vikings
    [HttpPost]
    public async Task<ActionResult<Viking>> Create([FromBody] Viking viking)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var createdViking = await _service.CreateVikingAsync(viking);

            if (createdViking.Aprobado)
            {
                _logger.LogInformation($"¡{createdViking.Nombre} está listo para el banquete en Valhalla! Categoría: {createdViking.Categoria}");
            }

            return CreatedAtAction(nameof(GetById), new { id = createdViking.Id }, createdViking);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear el vikingo");
            return StatusCode(500, "Error interno del servidor");
        }
    }

    // PUT: api/vikings/{id}
    [HttpPut("{id}")]
    public async Task<ActionResult<Viking>> Update(int id, [FromBody] Viking viking)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var updatedViking = await _service.UpdateVikingAsync(id, viking);
            if (updatedViking == null)
            {
                return NotFound($"Viking con ID {id} no encontrado");
            }

            if (updatedViking.Aprobado)
            {
                _logger.LogInformation($"¡{updatedViking.Nombre} está listo para el banquete en Valhalla! Categoría: {updatedViking.Categoria}");
            }

            return Ok(updatedViking);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error al actualizar el vikingo con ID {id}");
            return StatusCode(500, "Error interno del servidor");
        }
    }

    // DELETE: api/vikings/{id}
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        try
        {
            var result = await _service.DeleteVikingAsync(id);
            if (!result)
            {
                return NotFound($"Viking con ID {id} no encontrado");
            }

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error al eliminar el vikingo con ID {id}");
            return StatusCode(500, "Error interno del servidor");
        }
    }
}