using Microsoft.AspNetCore.Identity;

namespace EmployeeTraining.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? Address { get; set; }
        public int Age { get; set; }
    }
}
