using System.Linq;

namespace SurveyPortal.Models
{
    public interface ISurveyRepository
    {
        IQueryable<Survey> Surveys { get; }
        IQueryable<Question> Questions { get; }

        void CreateSurvey(Survey s);
        void SaveSurvey(Survey s);
        void DeleteSurvey(Survey s);

        void CreateQuestion(Question q);
        void SaveQuestion(Question q);
        void DeleteQuestion(Question q);
    }
}