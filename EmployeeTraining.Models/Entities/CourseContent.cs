using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeTraining.Models.Entities
{
    public class CourseContent
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        public string? VideoUrl { get; set; }
        public string? FileUrl { get; set; }

        public int CourseId { get; set; }
        [ForeignKey("CourseId")]
        public Course Course { get; set; }
    }
}
