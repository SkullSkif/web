using System.ComponentModel.DataAnnotations;

namespace lab1.DTOs
{
    public class ValeraDto
    {
        public int Id { get; set; }
        public int Health { get; set; }
        public int Mana { get; set; }
        public int Joy { get; set; }
        public int Fatigue { get; set; }
        public int Cash { get; set; }
        public int? UserId { get; set; }
        public string? UserName { get; set; }
    }

    public class CreateValeraDto
    {
        [Required]
        public int Health { get; set; }
        [Required]
        public int Mana { get; set; }
        [Required]
        public int Joy { get; set; }
        [Required]
        public int Fatigue { get; set; }
        [Required]
        public int Cash { get; set; }
    }

    public class UpdateValeraDto
    {
        [Required]
        public int Health { get; set; }
        [Required]
        public int Mana { get; set; }
        [Required]
        public int Joy { get; set; }
        [Required]
        public int Fatigue { get; set; }
        [Required]
        public int Cash { get; set; }
    }

    public class ActionResultDto
    {
        public bool Success { get; set; }
        public string? Message { get; set; }  
        public ValeraDto? Valera { get; set; } 
    }
}