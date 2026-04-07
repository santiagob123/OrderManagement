using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace OrderManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IConfiguration _config;

    public AuthController(IConfiguration config)
    {
        _config = config;
    }

    /// <summary>
    /// Genera un JWT "mockeado" pasándole el nombre de usuario y el rol deseado.
    /// Para probar restricciones, solicita "Admin" o "User" en el campo Role.
    /// </summary>
    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        // En una app real consultaríamos BD. Aquí confiamos en lo que pidan para testear.
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, "1"),
            new Claim(ClaimTypes.Name, request.Username),
            new Claim(ClaimTypes.Role, request.Role)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"] ?? "EstaEsUnaClaveSecretaMuyLargaYSeguraParaJWTDeOrderManagement"));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: "OrderManagementAPI",
            audience: "OrderManagementClients",
            claims: claims,
            expires: DateTime.Now.AddHours(2),
            signingCredentials: creds
        );

        var tokenHandler = new JwtSecurityTokenHandler();
        return Ok(new { token = tokenHandler.WriteToken(token) });
    }
}

public record LoginRequest(string Username, string Role);
