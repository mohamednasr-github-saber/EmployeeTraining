using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeTraining.Models.Entities
{
    public class Question
    {
        public int Id { get; set; }
        public string Text { get; set; }

        public string OptionA { get; set; }
        public string OptionB { get; set; }
        public string OptionC { get; set; }
        public string OptionD { get; set; }

        public string CorrectOption { get; set; }

        public int AssessmentId { get; set; }
        [ForeignKey("AssessmentId")]
        public Assessment Assessment { get; set; }
    }
}
