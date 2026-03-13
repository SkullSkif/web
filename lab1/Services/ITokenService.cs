using lab1.Models;

namespace lab1.Services
{
    public interface ITokenService
    {
        string CreateToken(User user, string role);
    }
}