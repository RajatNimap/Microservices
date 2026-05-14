using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using UserServices.Data;
using UserServices.Model;

namespace UserServices.Service
{

    public interface IAuthServices
    {
        Task<string> Autentication(LoginModal login);

    }
    public class AuthServices : IAuthServices
    {
        private readonly IConfiguration _configuration;
        private readonly DataContext _db;

        public AuthServices(DataContext db, IConfiguration configuration)
        {
            _db = db;
            _configuration = configuration;
        }

        public async Task<string> Autentication(LoginModal login)
        {
            var user = await _db.users.FirstOrDefaultAsync(x =>
              x.Email == login.Email &&
              x.Password == login.Password);

            if (user == null)
            {
                return null;
            }

            // Claims
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim("UserId", user.Id.ToString())
            };

            // Key
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(
                    _configuration["Jwt:Key"]!));

            // Credentials
            var creds = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);

            // Token
            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(2),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler()
                .WriteToken(token);
        
        }
    }
}
