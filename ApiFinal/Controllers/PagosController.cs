using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Proyecto_Final___Inmobiliaria.ApiInmobiliaria.data;
using Proyecto_Final___Inmobiliaria.ApiInmobiliaria.models;
using System.Security.Claims;


[Route("api/[controller]")]
[Authorize]
[ApiController]
public class PagosController : ControllerBase
{
    private readonly ConexionBD _context;

    public PagosController(ConexionBD context)
    {
        _context = context;
    }



    [HttpGet("contrato/{idContrato}")]
    public IActionResult GetPagosPorContrato(int idContrato)
    {
        // Obtener ID del propietario desde el token
        var propietarioId = Convert.ToInt32(User.FindFirstValue(ClaimTypes.NameIdentifier));

        // Buscar el contrato en la base
        var contrato = _context.contratos.FirstOrDefault(c => c.id == idContrato);
        if (contrato == null)
            return NotFound("No se encontró el contrato.");

        // Buscar el inmueble asociado a ese contrato
        var inmueble = _context.inmueble.FirstOrDefault(i => i.Id == contrato.id_inmueble);
        if (inmueble == null)
            return NotFound("El inmueble asociado no existe.");

        // Validar que el propietario del token sea dueño del inmueble
        if (inmueble.id_propietario != propietarioId)
            return Unauthorized("No tienes permiso para ver los pagos de este contrato.");

        // Obtener los pagos de ese contrato
        var pagos = _context.pagos
            .Where(p => p.id_contrato == idContrato)
            .OrderBy(p => p.numero_pago)
            .ToList();

        if (!pagos.Any())
            return Ok(new { mensaje = "Este contrato no tiene pagos registrados." });

        return Ok(pagos);
    }

}