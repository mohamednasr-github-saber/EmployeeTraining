using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EmployeeTraining.Models.Entities
{
    public class CourseCategory
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public string? Description { get; set; }

        public List<Course> Courses { get; set; } = new();
    }
}
