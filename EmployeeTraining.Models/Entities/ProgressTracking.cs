using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeTraining.Models.Entities
{
    public class ProgressTracking
    {
        public int Id { get; set; }

        public int EnrollmentId { get; set; }
        [ForeignKey("EnrollmentId")]
        public Enrollment Enrollment { get; set; }

        public int CourseContentId { get; set; }
        [ForeignKey("CourseContentId")]
        public CourseContent CourseContent { get; set; }

        public bool IsCompleted { get; set; }
        public DateTime? CompletedOn { get; set; }
    }
}
