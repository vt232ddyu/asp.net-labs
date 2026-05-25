using System.Linq;

namespace SurveyPortal.Models
{
    public class EFSurveyRepository : ISurveyRepository
    {
        private SurveyDbContext context;

        public EFSurveyRepository(SurveyDbContext ctx)
        {
            context = ctx;
        }

        public IQueryable<Survey> Surveys => context.Surveys;
        public IQueryable<Question> Questions => context.Questions;

        public void CreateSurvey(Survey s)
        {
            context.Add(s);
            context.SaveChanges();
        }

        public void SaveSurvey(Survey s)
        {
            context.Update(s); 
            context.SaveChanges();
        }

        public void DeleteSurvey(Survey s)
        {
            context.Remove(s);
            context.SaveChanges();
        }

        public void CreateQuestion(Question q)
        {
            context.Add(q);
            context.SaveChanges();
        }

        public void SaveQuestion(Question q)
        {
            context.Update(q);
            context.SaveChanges();
        }

        public void DeleteQuestion(Question q)
        {
            context.Remove(q);
            context.SaveChanges();
        }
    }
}