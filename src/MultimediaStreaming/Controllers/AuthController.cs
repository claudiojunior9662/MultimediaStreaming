using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using MultimediaStreaming.DTOs;

namespace MultimediaStreaming.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IConfiguration _configuration;

    public AuthController(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    /// <summary>
    /// Autentica o usuário e retorna um token JWT.
    /// Credencial demo: qualquer e-mail + senha "password".
    /// </summary>
    [HttpPost("login")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        // Demo: aceita qualquer e-mail com senha "password"
        if (string.IsNullOrWhiteSpace(request.Password) || request.Password != "password")
            return Unauthorized(new { Message = "Credenciais inválidas." });

        var token = GenerateJwtToken(request.Email);
        return Ok(new { Token = token });
    }

    private string GenerateJwtToken(string email)
    {
        var jwtSection = _configuration.GetSection("Jwt");
        var secretKey = jwtSection["SecretKey"]!;
        var issuer    = jwtSection["Issuer"]!;
        var audience  = jwtSection["Audience"]!;
        var expMinutes = int.Parse(jwtSection["ExpiresInMinutes"] ?? "60");

        var signingKey  = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.Email, email),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            issuer:             issuer,
            audience:           audience,
            claims:             claims,
            expires:            DateTime.UtcNow.AddMinutes(expMinutes),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
