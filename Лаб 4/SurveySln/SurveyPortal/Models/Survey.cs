using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SurveyPortal.Models
{
    public class Survey
    {
        public long SurveyID { get; set; }

        [Required(ErrorMessage = "Будь ласка, введіть назву опитування")]
        [StringLength(100, ErrorMessage = "Назва не може перевищувати 100 символів")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Будь ласка, введіть опис опитування")]
        [StringLength(500, ErrorMessage = "Опис не може перевищувати 500 символів")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Будь ласка, вкажіть категорію опитування")]
        public string Category { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public List<Question> Questions { get; set; } = new List<Question>();
    }
}