using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Shopping.DTO;
using Shopping.Models; // <-- for Customer
using Shopping.ApplicationDataBaseContext;
using Shopping.DTO.Register;
using Microsoft.AspNetCore.Authorization;   // <-- for AppDbContext

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IConfiguration _config;
    private readonly AppDbContext _context;

    public AuthController(IConfiguration config, AppDbContext context)
    {
        _config = config;
        _context = context;
    }

    [HttpPost("register")]
    [AllowAnonymous] // 👈 open to everyone
    public IActionResult Register(RegisterDto dto)
    {
        if (_context.Customers.Any(c => c.Email == dto.Email))
            return BadRequest("User already exists");

        var customer = new Customer
        {
            Name = dto.Name,
            Email = dto.Email,
            Password = dto.Password,
            PhoneNumber = dto.PhoneNumber

        };
        if (dto.Password != dto.ConfirmPassword)
            return BadRequest("Passwords do not match.");


        _context.Customers.Add(customer);
        _context.SaveChanges();

        return Ok("User registered successfully");
    }

    [HttpPost("login")]
    [AllowAnonymous] // 👈 open to everyone
    public IActionResult Login(LoginDto dto)
    {
        var user = _context.Customers
            .FirstOrDefault(c => c.Email == dto.Email && c.Password == dto.Password);

            

        if (user == null)
            return Unauthorized("Invalid credentials");

        var token = GenerateJwtToken(user);
        return Ok(new { token });
    }

    // --- JWT GENERATOR ---
    private string GenerateJwtToken(Customer user)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.Name, user.Name),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim("CustomerId", user.Id.ToString())
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.Now.AddMinutes(Convert.ToDouble(_config["Jwt:ExpireMinutes"])),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
