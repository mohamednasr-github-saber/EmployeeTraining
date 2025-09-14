using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeTraining.Models.Entities
{
    public class Assessment
    {
        public int Id { get; set; }
        public string Title { get; set; }

        public int CourseId { get; set; }
        [ForeignKey("CourseId")]
        public Course Course { get; set; }

        public List<Question> Questions { get; set; } = new();
    }
}
