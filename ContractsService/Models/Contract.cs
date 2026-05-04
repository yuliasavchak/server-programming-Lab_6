using System.ComponentModel.DataAnnotations;

namespace ContractsService.Models
{
    public class Contract
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Поле 'Команда' є обов'язковим")]
        [Display(Name = "Команда")]
        public int TeamId { get; set; }

        [Required(ErrorMessage = "Поле 'Гравець' є обов'язковим")]
        [Display(Name = "Гравець")]
        public int PlayerId { get; set; }

        [Required(ErrorMessage = "Поле 'Сезон (Період)' є обов'язковим")]
        [RegularExpression(@"^\d{4}-\d{4}$", ErrorMessage = "Формат сезону має бути РРРР-РРРР (напр. 2024-2025)")]
        [Display(Name = "Сезон (Період)")]
        public string Season { get; set; } = string.Empty;

        [Required(ErrorMessage = "Поле 'Зарплата' є обов'язковим")]
        [Range(0, 100000000, ErrorMessage = "Будь ласка, введіть коректне число")]
        [DataType(DataType.Currency)]
        [Display(Name = "Зарплата ($)")]
        public decimal Salary { get; set; }
    }
}