using System.ComponentModel.DataAnnotations;

namespace TeamsService.Models
{
    public class Team
    {
        public int Id { get; set; }

        [Display(Name = "Назва команди")]
        [Required(ErrorMessage = "Поле 'Назва команди' є обов'язковим")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Місто")]
        [Required(ErrorMessage = "Поле 'Місто' є обов'язковим")]
        public string City { get; set; } = string.Empty;

        [Display(Name = "Тренер")]
        [Required(ErrorMessage = "Поле 'Тренер' є обов'язковим")]
        public string Coach { get; set; } = string.Empty;

        [Display(Name = "Рік заснування")]
        [Required(ErrorMessage = "Поле 'Рік заснування' є обов'язковим")]
        [Range(1, 2026, ErrorMessage = "Рік заснування може бути в межах 1-2026")]
        public int FoundationYear { get; set; }

        [Display(Name = "Ліга")]
        [Required(ErrorMessage = "Поле 'Ліга' є обов'язковим")]
        public string League { get; set; } = string.Empty;

    }
}