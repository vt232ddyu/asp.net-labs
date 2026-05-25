using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SurveyLibrary;
using System.Linq;

namespace SurveyPortal.Controllers
{
    [Authorize]
    public class AdminController : Controller
    {
        private readonly ISurveyRepository repository;

        public AdminController(ISurveyRepository repo)
        {
            repository = repo;
        }

        public IActionResult Index() => View(repository.Surveys.ToList());

        public IActionResult Details(long surveyId)
        {
            var survey = repository.Surveys
                .Include(s => s.Questions) 
                .FirstOrDefault(s => s.SurveyID == surveyId);

            if (survey == null) return NotFound();
            return View(survey);
        }

        public IActionResult Create() => View("Edit", new Survey());

        public IActionResult Edit(long surveyId)
        {
            var survey = repository.Surveys.FirstOrDefault(s => s.SurveyID == surveyId);
            if (survey == null) return NotFound();
            return View(survey);
        }

        [HttpPost]
        public IActionResult Save(Survey survey)
        {
            if (ModelState.IsValid)
            {
                if (survey.SurveyID == 0)
                {
                    repository.CreateSurvey(survey);
                    TempData["message"] = $"{survey.Title} було успішно створено!";
                }
                else
                {
                    repository.SaveSurvey(survey);
                    TempData["message"] = $"{survey.Title} було успішно збережено!";
                }
                return RedirectToAction("Index");
            }
            else
            {
                return View("Edit", survey);
            }
        }

        public IActionResult Delete(long surveyId)
        {
            var survey = repository.Surveys.FirstOrDefault(s => s.SurveyID == surveyId);
            if (survey == null) return NotFound();
            return View(survey);
        }

        [HttpPost]
        public IActionResult DeleteConfirm(long surveyID)
        {
            var deletedSurvey = repository.Surveys.FirstOrDefault(s => s.SurveyID == surveyID);
            if (deletedSurvey != null)
            {
                repository.DeleteSurvey(deletedSurvey);
                TempData["message"] = $"{deletedSurvey.Title} було видалено.";
            }
            return RedirectToAction("Index");
        }
    }
}