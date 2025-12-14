using System.ComponentModel.DataAnnotations;

namespace MyApp.WebApi.ViewModels
{
    public class StudentViewModel
    {
        [Required(ErrorMessage = "Ім'я студента є обов'язковим")]
        [StringLength(50, ErrorMessage = "Ім'я не може бути довше за 50 символів")]
        public string Name { get; set; }

        [Range(1, 100, ErrorMessage = "Рівень має бути від 1 до 100")]
        public int Level { get; set; }
    }
}
