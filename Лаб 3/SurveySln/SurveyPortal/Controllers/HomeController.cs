using Microsoft.AspNetCore.Mvc;
using SurveyPortal.Models;
using SurveyPortal.Models.ViewModels;
using System.Linq;

namespace SurveyPortal.Controllers
{
    public class HomeController : Controller
    {
        private ISurveyRepository repository;
        public int PageSize = 3;

        public HomeController(ISurveyRepository repo)
        {
            repository = repo;
        }

        public IActionResult Index(string? category, int surveyPage = 1)
        {
            return View(new SurveysListViewModel
            {
                Surveys = repository.Surveys
                    .Where(s => category == null || s.Category == category)
                    .OrderBy(s => s.Title)
                    .Skip((surveyPage - 1) * PageSize)
                    .Take(PageSize),

                PagingInfo = new PagingInfo
                {
                    CurrentPage = surveyPage,
                    ItemsPerPage = PageSize,
                    TotalItems = category == null
                        ? repository.Surveys.Count()
                        : repository.Surveys.Where(s => s.Category == category).Count()
                },
                CurrentCategory = category
            });
        }
    }
}