using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeTraining.Models.Entities
{
    public class Course
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        public string? Description { get; set; }
        public string? ImageUrl { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        [Required]
        public int DurationHours { get; set; }

        // Category
        public int CourseCategoryId { get; set; }
        [ForeignKey("CourseCategoryId")]
        public CourseCategory CourseCategory { get; set; }

        // optional link to Identity user (Instructor)
        public string? InstructorId { get; set; }
        [ForeignKey("InstructorId")]
        public ApplicationUser? Instructor { get; set; }

        public List<CourseContent> CourseContents { get; set; } = new();
        public List<Enrollment> Enrollments { get; set; } = new();
        public List<Feedback> Feedbacks { get; set; } = new();
        public List<Assessment> Assessments { get; set; } = new();

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
