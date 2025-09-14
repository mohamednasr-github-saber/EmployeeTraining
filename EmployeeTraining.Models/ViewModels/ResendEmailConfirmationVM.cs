using System.ComponentModel.DataAnnotations;

namespace EmployeeTraining.Models.ViewModels
{
    public class ResendEmailConfirmationVM
    {
        [Required]
        public string UserNameOREmail { get; set; } = null!;
    }
}
