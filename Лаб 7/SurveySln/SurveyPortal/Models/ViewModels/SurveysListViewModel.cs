using System.Collections.Generic;
using SurveyLibrary;

namespace SurveyPortal.Models.ViewModels
{
    public class SurveysListViewModel
    {
        public IEnumerable<Survey> Surveys { get; set; } = Enumerable.Empty<Survey>();
        public PagingInfo PagingInfo { get; set; } = new PagingInfo();
        public string? CurrentCategory { get; set; }
    }
}