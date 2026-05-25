using System.Collections.Generic;

namespace SurveyPortal.Models
{
    public class SurveyProgress
    {
        public int SurveyId { get; set; }
        public string SurveyTitle { get; set; } = string.Empty;

        public Dictionary<string, string> Answers { get; set; } = new Dictionary<string, string>();
    }
}