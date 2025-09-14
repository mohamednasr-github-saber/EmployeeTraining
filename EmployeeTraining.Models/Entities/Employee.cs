using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EmployeeTraining.Models.Entities
{
    public class Employee
    {
        public int Id { get; set; }

        [Required]
        public string FullName { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        public string? Phone { get; set; }
        public string? Department { get; set; }
        public DateTime? HireDate { get; set; }

        public List<Enrollment> Enrollments { get; set; } = new();
    }
}
