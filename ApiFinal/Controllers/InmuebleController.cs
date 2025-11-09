using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Proyecto_Final___Inmobiliaria.ApiInmobiliaria.data;
using Proyecto_Final___Inmobiliaria.ApiInmobiliaria.models;
using System.Security.Claims;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class InmuebleController : ControllerBase
{
    private readonly ConexionBD _context;

    public InmuebleController(ConexionBD context)
    {
        _context = context;
    }

    // 🔹 Listar los inmuebles del propietario autenticado
    [HttpGet("mis-inmuebles")]
    public IActionResult GetMisInmuebles()
    {
        var propietarioId = Convert.ToInt32(User.FindFirstValue(ClaimTypes.NameIdentifier));

        var inmuebles = _context.inmueble
            .Where(i => i.id_propietario == propietarioId)
            .ToList();

        return Ok(inmuebles);
    }
    [Authorize]
    [HttpPut("cambiar-estado/{id}")]
    public IActionResult CambiarEstado(int id, [FromBody] CambiarEstadoRequest request)
    {
        // Obtener el ID del propietario autenticado desde el token
        var propietarioId = Convert.ToInt32(User.FindFirstValue(ClaimTypes.NameIdentifier));

        // Buscar el inmueble que coincida con el id y pertenezca al propietario
        var inmueble = _context.inmueble.FirstOrDefault(i => i.Id == id);

        if (inmueble == null)
            return NotFound("No se encontró el inmueble.");

        // Verificar que el inmueble sea del propietario autenticado
        if (inmueble.id_propietario != propietarioId)
            return Unauthorized("No puede modificar este inmueble porque no es el propietario.");

        // Validar que el estado sea válido
        var estadoValido = new[] { "DISPONIBLE", "SUSPENDIDO", "OCUPADO" };
        if (!estadoValido.Contains(request.NuevoEstado.ToUpper()))
            return BadRequest("El estado debe ser 'DISPONIBLE', 'SUSPENDIDO' u 'OCUPADO'.");

        // Actualizar estado
        inmueble.estado = request.NuevoEstado.ToUpper();
        _context.SaveChanges();

        return Ok(new
        {
            mensaje = "Estado del inmueble actualizado correctamente",
            nuevoEstado = inmueble.estado
        });
    }

    [HttpGet("contratos/{id}")]
    public IActionResult GetContratosPorInmueble(int id)
    {
        var token = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var inmueble = _context.inmueble.FirstOrDefault(i => i.Id == id);
        if (token != inmueble.id_propietario.ToString()) return Unauthorized("No tienes permiso para ver los contratos de este inmueble.");
        var contratos = _context.contratos
        .Where(c => c.id_inmueble == id)
        .ToList();

        return Ok(contratos);
    }
    
[HttpPost("cargar")]
public IActionResult CargarInmueble([FromForm] IFormFile? imagen, [FromForm] string inmuebleJson)
{
    try
    {
        // Deserializar el JSON recibido a objeto Inmueble
        var inmueble = System.Text.Json.JsonSerializer.Deserialize<Inmueble>(inmuebleJson);
        if (inmueble == null)
            return BadRequest("Datos del inmueble inválidos");

        // Obtener el ID del propietario desde el token
        var propietarioId = Convert.ToInt32(User.FindFirstValue(ClaimTypes.NameIdentifier));
            inmueble.id_propietario = propietarioId;
        
        if(inmueble.id_tipo <= 0) return BadRequest("El tipo de inmueble es inválido");
        // Manejo de la imagen (opcional)
        if (imagen != null && imagen.Length > 0)
        {
            string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            string fileName = Guid.NewGuid().ToString() + Path.GetExtension(imagen.FileName);
            string filePath = Path.Combine(uploadsFolder, fileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                imagen.CopyTo(fileStream);
            }

            var baseUrl = $"{Request.Scheme}://{Request.Host}";
            inmueble.imagen = $"{baseUrl}/uploads/{fileName}";
        }
        else
        {
            inmueble.imagen = "https://placehold.co/600x400";
        }

        // Guardar el inmueble en la BD
        _context.inmueble.Add(inmueble);
        _context.SaveChanges();

        return CreatedAtAction(nameof(GetMisInmuebles), new { id = inmueble.Id }, inmueble);
    }
    catch (Exception ex)
    {
        return BadRequest(new { mensaje = "Error al cargar el inmueble", error = ex.Message });
    }
}
}
