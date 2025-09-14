using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeTraining.Models.Entities
{
    public class Enrollment
    {
        public int Id { get; set; }

        public int EmployeeId { get; set; }
        [ForeignKey("EmployeeId")]
        public Employee Employee { get; set; }

        public int CourseId { get; set; }
        [ForeignKey("CourseId")]
        public Course Course { get; set; }

        public DateTime EnrolledOn { get; set; }
        public bool IsCompleted { get; set; }

        public List<ProgressTracking> ProgressTrackings { get; set; } = new();
    }
}
