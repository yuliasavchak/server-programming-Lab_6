using System.ComponentModel.DataAnnotations;

namespace PlayersService.Models
{
    public class Player
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Поле 'Прізвище' є обов'язковим")]
        [Display(Name = "Прізвище")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Поле 'Ім'я' є обов'язковим")]
        [Display(Name = "Ім'я")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Поле 'Електронна пошта' є обов'язковим")]
        [Display(Name = "Електронна пошта")]
        public string? UserEmail { get; set; }

        [Required(ErrorMessage = "Поле 'Рік народження' є обов'язковим")]
        [Range(1900, 2026, ErrorMessage = "Рік народження має бути від 1900 до 2026")]
        [Display(Name = "Рік народження")]
        public int BirthYear { get; set; }

        [Required(ErrorMessage = "Поле 'Позиція' є обов'язковим")]
        [Display(Name = "Позиція")]
        public string Position { get; set; } = string.Empty;

        [Required(ErrorMessage = "Поле 'Ігровий номер' є обов'язковим")]
        [Range(1, 99, ErrorMessage = "Номер має бути від 1 до 99")]
        [Display(Name = "Номер")]
        public int Number { get; set; }

        public string FullName => $"{LastName} {FirstName}";

    }
}