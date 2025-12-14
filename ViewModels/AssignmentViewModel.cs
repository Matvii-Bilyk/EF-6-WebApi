using System.ComponentModel.DataAnnotations;

namespace MyApp.WebApi.ViewModels
{
    public class AssignmentViewModel
    {
        [Required(ErrorMessage = "Назва обов'язкова")]
        [StringLength(100, ErrorMessage = "Назва не може бути довша за 100 символів")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Тип завдання обов'язковий")]
        [StringLength(50, ErrorMessage = "Тип не може бути довший за 50 символів")]
        public string Type { get; set; }

        [Range(0, 100, ErrorMessage = "Оцінка має бути від 0 до 100")]
        public int Score { get; set; }

        [Range(1, 10, ErrorMessage = "Рівень має бути від 1 до 10")]
        public int LevelRequired { get; set; }

        public bool Completed { get; set; }
    }
}
