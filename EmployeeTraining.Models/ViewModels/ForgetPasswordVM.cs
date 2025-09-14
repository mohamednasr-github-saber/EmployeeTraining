using System.ComponentModel.DataAnnotations;

namespace EmployeeTraining.Models.ViewModels
{
    public class ForgetPasswordVM
    {
        [Required]
        public string UserNameOREmail { get; set; } = null!;
    }
}
