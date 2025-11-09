using System.Linq;
using System.Numerics;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Proyecto_Final___Inmobiliaria.ApiInmobiliaria.data;
using Proyecto_Final___Inmobiliaria.ApiInmobiliaria.models;

[Authorize]
[ApiController]
[Route("api/[controller]")]

public class PropietarioController : ControllerBase
{
    private readonly ConexionBD _context;

    private readonly IConfiguration _configuration;
    

    public PropietarioController(ConexionBD context, IConfiguration configuration)
    {
        _context = context;
    }

    [HttpGet("perfil")]
    public IActionResult VerPerfil()
    {
        var id = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var propietario = _context.propietarios.Where(p => p.Id == Convert.ToInt32(id)).FirstOrDefault();
        if (propietario == null) return NotFound();

        return Ok(propietario);
    }

    [HttpPut("perfil")]
    public IActionResult EditarPerfil([FromBody] Propietario datos)
    {
        var id = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var propietario = _context.propietarios.Where(p => p.Id == Convert.ToInt32(id)).FirstOrDefault();
        if (propietario == null) return NotFound();

        propietario.Nombre = datos.Nombre;
        propietario.Telefono = datos.Telefono;
        propietario.Direccion = datos.Direccion;
        propietario.Email = datos.Email;

        _context.SaveChanges();
        return Ok(new { mensaje = "Perfil actualizado" });
    }


    [HttpPost("cambiar-clave")]
    public IActionResult CambiarClave([FromForm] CambiarClaveRequest model)
{
    var id = User.FindFirstValue(ClaimTypes.NameIdentifier);
    var propietario = _context.propietarios.FirstOrDefault(p => p.Id == Convert.ToInt32(id));
    if (propietario == null) return NotFound();

    // Verificar la clave actual
    if (!BCrypt.Net.BCrypt.Verify(model.ClaveActual, propietario.Password))
        return Unauthorized("La clave actual no es correcta.");

    // Guardar la nueva clave encriptada
    propietario.Password = BCrypt.Net.BCrypt.HashPassword(model.ClaveNueva);
    _context.SaveChanges();

    return Ok(new { mensaje = "Clave actualizada correctamente" });
}
}