using Microsoft.AspNetCore.Identity;

namespace lab1.Models
{
    public class User : IdentityUser<int>
    {
        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiryTime { get; set; }
        
        // Навигационное свойство для связи с Валерами
        public ICollection<Valera> Valeras { get; set; } = new List<Valera>();
    }

    public class Role : IdentityRole<int>
    {
    }
}