using Microsoft.AspNetCore.Mvc;
using SurveyPortal.Models;
using System.Linq;

namespace SurveyPortal.Components
{
    public class NavigationMenuViewComponent : ViewComponent
    {
        private ISurveyRepository repository;

        public NavigationMenuViewComponent(ISurveyRepository repo)
        {
            repository = repo;
        }

        public IViewComponentResult Invoke()
        {
            ViewBag.SelectedCategory = RouteData?.Values["category"];

            var categories = repository.Surveys
                .Select(x => x.Category)
                .Distinct()
                .OrderBy(x => x);

            return View(categories);
        }
    }
}