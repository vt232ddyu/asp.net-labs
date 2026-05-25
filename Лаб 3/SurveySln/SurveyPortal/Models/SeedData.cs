using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace SurveyPortal.Models
{
    public static class SeedData
    {
        public static void EnsurePopulated(IApplicationBuilder app)
        {
            SurveyDbContext context = app.ApplicationServices
                .CreateScope().ServiceProvider
                .GetRequiredService<SurveyDbContext>();

            if (context.Database.GetPendingMigrations().Any())
            {
                context.Database.Migrate();
            }

            if (!context.Surveys.Any())
            {
                context.Surveys.AddRange(
                    new Survey
                    {
                        Title = "Використання штучного інтелекту в навчанні",
                        Description = "Дізнаємося, як часто студенти використовують ChatGPT та інші ШІ-інструменти під час підготовки до занять.",
                        Category = "Технології та Освіта",
                        CreatedAt = DateTime.UtcNow
                    },
                    new Survey
                    {
                        Title = "Задоволеність дистанційним форматом роботи",
                        Description = "Опитування для працівників компанії щодо комфорту та продуктивності домашнього офісу.",
                        Category = "Кар'єра",
                        CreatedAt = DateTime.UtcNow
                    },
                    new Survey
                    {
                        Title = "Оцінка якості послуг у студентській їдальні",
                        Description = "Допоможіть покращити меню та сервіс. Ваша думка важлива для нас!",
                        Category = "Побут",
                        CreatedAt = DateTime.UtcNow
                    },
                    new Survey
                    {
                        Title = "Екологічні звички та сортування сміття",
                        Description = "Чи сортуєте ви відходи вдома та які труднощі у вас виникають із цим?",
                        Category = "Екологія",
                        CreatedAt = DateTime.UtcNow
                    },
                    new Survey
                    {
                        Title = "Якому спорту ви віддаєте перевагу?",
                        Description = "Коротке опитування для визначення найпопулярніших спортивних секцій в університеті.",
                        Category = "Здоров'я та Спорт",
                        CreatedAt = DateTime.UtcNow
                    }
                );
                context.SaveChanges();
            }
        }
    }
}