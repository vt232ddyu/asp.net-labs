using System.ComponentModel.DataAnnotations;

namespace SurveyPortal.Models
{
    public class Question
    {
        public long QuestionID { get; set; }

        [Required(ErrorMessage = "Будь ласка, введіть текст питання")]
        [StringLength(250, ErrorMessage = "Текст питання не може бути довшим за 250 символів")]
        public string Text { get; set; } = string.Empty;

        [Required(ErrorMessage = "Будь ласка, вкажіть тип відповіді (текст, вибір тощо)")]
        public string QuestionType { get; set; } = "Text";

        public long SurveyID { get; set; }

        public Survey? Survey { get; set; }
    }
}