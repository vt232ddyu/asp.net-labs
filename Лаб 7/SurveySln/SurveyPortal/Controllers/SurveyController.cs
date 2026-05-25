using Microsoft.AspNetCore.Mvc;
using SurveyLibrary;
using SurveyPortal.Infrastructure;
using SurveyPortal.Models;
using System.Collections.Generic;
using System.Linq;

namespace SurveyPortal.Controllers
{
    public class SurveyController : Controller
    {
        private readonly ISurveyRepository repository;

        public SurveyController(ISurveyRepository repo)
        {
            repository = repo;
        }

        public IActionResult Take(int surveyId)
        {
            var survey = repository.Surveys.FirstOrDefault(s => s.SurveyID == surveyId);
            if (survey == null) return NotFound();

            var sessionProgress = HttpContext.Session.GetJson<List<SurveyProgress>>("SurveyDrafts") ?? new List<SurveyProgress>();

            var currentProgress = sessionProgress.FirstOrDefault(p => p.SurveyId == surveyId) ?? new SurveyProgress
            {
                SurveyId = surveyId,
                SurveyTitle = survey.Title
            };

            ViewBag.Survey = survey;
            return View(currentProgress);
        }

        [HttpPost]
        public IActionResult SaveDraft(int surveyId, Dictionary<string, string> answers)
        {
            var sessionProgress = HttpContext.Session.GetJson<List<SurveyProgress>>("SurveyDrafts") ?? new List<SurveyProgress>();

            var existingProgress = sessionProgress.FirstOrDefault(p => p.SurveyId == surveyId);
            if (existingProgress != null)
            {
                existingProgress.Answers = answers;
            }
            else
            {
                var survey = repository.Surveys.FirstOrDefault(s => s.SurveyID == surveyId);
                sessionProgress.Add(new SurveyProgress
                {
                    SurveyId = surveyId,
                    SurveyTitle = survey?.Title ?? "Опитування",
                    Answers = answers
                });
            }

            HttpContext.Session.SetJson("SurveyDrafts", sessionProgress);

            TempData["Message"] = "Прогрес опитування збережено у сесії!";
            return RedirectToAction("Take", new { surveyId = surveyId });
        }

        [HttpPost]
        public IActionResult SubmitSurvey(int surveyId)
        {
            var sessionProgress = HttpContext.Session.GetJson<List<SurveyProgress>>("SurveyDrafts") ?? new List<SurveyProgress>();
            var existingProgress = sessionProgress.FirstOrDefault(p => p.SurveyId == surveyId);

            if (existingProgress != null)
            {
                sessionProgress.Remove(existingProgress);
                HttpContext.Session.SetJson("SurveyDrafts", sessionProgress);
            }

            TempData["Message"] = "Дякуємо! Опитування успішно завершено та надіслано.";
            return RedirectToAction("Index", "Home");
        }
    }
}