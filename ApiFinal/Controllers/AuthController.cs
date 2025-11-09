using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Proyecto_Final___Inmobiliaria.ApiInmobiliaria.data;
using Proyecto_Final___Inmobiliaria.ApiInmobiliaria.models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;


[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IConfiguration _configuration;
    private readonly ConexionBD _context;

    public AuthController(ConexionBD context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

[HttpPost]
[Route("login")]
public IActionResult Login([FromBody] LoginRequest model)
{
    if (string.IsNullOrWhiteSpace(model.Email) || string.IsNullOrWhiteSpace(model.Password))
    {
        return BadRequest("El email y la contraseña son obligatorios.");
    }

    var propietario = _context.propietarios.FirstOrDefault(u => u.Email == model.Email);
    if (propietario == null)
    {
        return Unauthorized("Usuario no encontrado");
    }

    if (!BCrypt.Net.BCrypt.Verify(model.Password, propietario.Password))
    {
        return Unauthorized("Credenciales inválidas");
    }

    var token = GenerateToken(propietario);

        return Ok (token);
   
}


    private string GenerateToken(Propietario user)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"]);

        var claims = new[]
        {
        new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
        new Claim(JwtRegisteredClaimNames.Email, user.Email),
        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
    };

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddMinutes(30),
            Issuer = _configuration["Jwt:Issuer"],
            Audience = _configuration["Jwt:Audience"],
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }
    /*[HttpPost("hashPasswords")]
    public IActionResult HashExistingPasswords()
    {
        var propietarios = _context.propietarios.ToList();

        foreach (var p in propietarios)
        {
            // Solo si la contraseña aún no está hasheada
            if (!p.Password.StartsWith("$2b$")) // así empiezan los hashes de BCrypt
            {
                p.Password = BCrypt.Net.BCrypt.HashPassword(p.Password);
            }
        }

        _context.SaveChanges();

        return Ok("Contraseñas actualizadas correctamente.");
    }*/
}