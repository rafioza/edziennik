using AngularApp3.Server.Models;
using AngularApp3.Server.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AngularApp3.Server.Controllers
{
    /*[ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDto request)
        {
            if (request == null) return BadRequest();

            User user = _context.Users.Where(u => u.Login == request.Username && u.Password == request.Password).FirstOrDefault();
            if (user != null)
            {
                var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(TokenService.Key));
                var signinCredentials = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);
                var tokeOptions = new JwtSecurityToken(
                    issuer: "https://localhost:7211",
                    audience: "https://localhost:7211",
                    claims: [new Claim(ClaimTypes.Name, user.Login)],
                    expires: DateTime.Now.AddMinutes(5),
                    signingCredentials: signinCredentials
                );
                var tokenString = new JwtSecurityTokenHandler().WriteToken(tokeOptions);
                return Ok(new AuthenticatedResponse { Token = tokenString });
            }
            return Unauthorized("Nieprawidłowy login lub hasło");
        }
    }

    */

    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _userContext;
        private readonly ITokenService _tokenService;
        public AuthController(AppDbContext userContext, ITokenService tokenService)
        {
            _userContext = userContext ?? throw new ArgumentNullException(nameof(userContext));
            _tokenService = tokenService ?? throw new ArgumentNullException(nameof(tokenService));
        }
        [HttpPost, Route("login")]
        public IActionResult Login([FromBody] LoginDto loginModel)
        {
            if (loginModel is null)
            {
                return BadRequest("Invalid client request");
            }
            var user = _userContext.Users.FirstOrDefault(u =>
                (u.Login == loginModel.Username) && (u.Password == loginModel.Password));

            if (user is null)
                return Unauthorized();

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, loginModel.Username)
            };

            if (user.Type == 1)
            {
                claims.Add(new(ClaimTypes.Role, "Student"));
            } else if (user.Type == 2)
            {
                claims.Add(new(ClaimTypes.Role, "Teacher"));
            }

            var accessToken = _tokenService.GenerateAccessToken(claims);
            var refreshToken = _tokenService.GenerateRefreshToken();
            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
            _userContext.SaveChanges();
            return Ok(new AuthenticatedResponse
            {
                Token = accessToken,
                RefreshToken = refreshToken
            });
        }
    }

    public record LoginDto(string Username, string Password);
    public class AuthenticatedResponse
    {
        public string Token { get; set; }
        public string RefreshToken { get; set; }
    }
}
