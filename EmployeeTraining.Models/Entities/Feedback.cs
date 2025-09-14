using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeTraining.Models.Entities
{
    public class Feedback
    {
        public int Id { get; set; }

        public int CourseId { get; set; }
        [ForeignKey("CourseId")]
        public Course Course { get; set; }

        public int EmployeeId { get; set; }
        [ForeignKey("EmployeeId")]
        public Employee Employee { get; set; }

        public string Comments { get; set; }
        public int Rating { get; set; }
        public DateTime SubmittedOn { get; set; } = DateTime.UtcNow;
    }
}
