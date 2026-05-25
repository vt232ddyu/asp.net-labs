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

        public IActionResult Index(int surveyPage = 1)
        {
            return View(new SurveysListViewModel
            {
                Surveys = repository.Surveys
                    .OrderBy(s => s.Title)
                    .Skip((surveyPage - 1) * PageSize)
                    .Take(PageSize),

                PagingInfo = new PagingInfo
                {
                    CurrentPage = surveyPage,
                    ItemsPerPage = PageSize,
                    TotalItems = repository.Surveys.Count()
                }
            });
        }
    }
}