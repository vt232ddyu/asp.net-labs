using Microsoft.AspNetCore.Mvc;

namespace MvcLabApp.Controllers
{
    public class LabController : Controller
    {
        [HttpGet("info")]
        public IActionResult Info()
        {
            ViewBag.LabNumber = "3";
            ViewBag.Topic = "Розробка веб-додатків та робота з Middleware в ASP.NET Core";
            ViewBag.Goal = "Ознайомитися з основами створення WebAPI, MVC додатків та принципами роботи Middleware.";
            ViewBag.Author = "Денисюк Денис";

            return View();
        }
    }
}