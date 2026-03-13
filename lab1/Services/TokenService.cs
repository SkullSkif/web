using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using lab1.Models;

namespace lab1.Services
{
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _configuration;
        private readonly SymmetricSecurityKey _key;

        public TokenService(IConfiguration configuration)
        {
            _configuration = configuration;
            
            // Берем ключ из конфигурации или используем запасной
            var signingKey = _configuration["JWT:SigningKey"] ?? 
                "super-secret-key-for-valera-project-2024-change-this-make-it-longer-please";
            
            // Убеждаемся, что ключ достаточно длинный (минимум 64 символа для HmacSha512)
            if (signingKey.Length < 64)
            {
                // Дополняем ключ до нужной длины
                signingKey = signingKey.PadRight(64, 'x');
            }
            
            Console.WriteLine($"Длина ключа: {signingKey.Length} символов");
            _key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey));
        }

        public string CreateToken(User user, string role)
        {
            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Email, user.Email ?? ""),
                new Claim(JwtRegisteredClaimNames.Name, user.UserName ?? ""),
                new Claim(JwtRegisteredClaimNames.NameId, user.Id.ToString()),
                new Claim(ClaimTypes.Role, role)
            };

            // Используем HmacSha256 вместо HmacSha512 (требует меньше бит)
            var creds = new SigningCredentials(_key, SecurityAlgorithms.HmacSha256Signature);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.Now.AddDays(7),
                SigningCredentials = creds,
                Issuer = _configuration["JWT:Issuer"],
                Audience = _configuration["JWT:Audience"]
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }
    }
}