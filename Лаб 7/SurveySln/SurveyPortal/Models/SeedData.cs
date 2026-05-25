using Microsoft.EntityFrameworkCore;
using SurveyLibrary;

namespace SurveyPortal.Models
{
    public class SeedData
    {
        public static void EnsurePopulated(IApplicationBuilder app)
        {
            using var scope = app.ApplicationServices.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<SurveyDbContext>();
            
            if (context.Database.GetPendingMigrations().Any())
            {
                context.Database.Migrate();
            }
            
            if (!context.Surveys.Any())
            {
                context.Surveys.AddRange(
                    new Survey
                    {
                        Title = "Опитування про задоволеність",
                        Description = "Опитування для визначення рівня задоволеності клієнтів",
                        Category = "Задоволеність",
                        CreatedAt = DateTime.Now,
                        Questions = new List<Question>
                        {
                            new Question { Text = "Як ви оцінюєте наш сервіс?", QuestionType = "Text" },
                            new Question { Text = "Чи рекомененда би ви нас друзям?", QuestionType = "Choice" }
                        }
                    },
                    new Survey
                    {
                        Title = "Опитування для лайфстайлу",
                        Description = "Дослідження звичок та інтересів",
                        Category = "Лайфстайл",
                        CreatedAt = DateTime.Now,
                        Questions = new List<Question>
                        {
                            new Question { Text = "Скільки разів на добу ви користуєтесь соцмережами?", QuestionType = "Text" }
                        }
                    }
                );
                context.SaveChanges();
            }
        }
    }
}