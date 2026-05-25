using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SurveyLibrary;

namespace SurveyAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class SurveysController : ControllerBase
    {
        private readonly ISurveyRepository repository;

        public SurveysController(ISurveyRepository repo)
        {
            repository = repo;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(repository.Surveys.ToList());
        }

        [HttpGet("{id}")]
        public IActionResult Get(long id)
        {
            var survey = repository.Surveys.FirstOrDefault(s => s.SurveyID == id);
            if (survey == null) return NotFound();
            return Ok(survey);
        }

        [HttpPost]
        public IActionResult Post([FromBody] Survey survey)
        {
            if (ModelState.IsValid)
            {
                repository.CreateSurvey(survey);
                return CreatedAtAction(nameof(Get), new { id = survey.SurveyID }, survey);
            }
            return BadRequest(ModelState);
        }

        [HttpPut("{id}")]
        public IActionResult Put(long id, [FromBody] Survey survey)
        {
            if (id != survey.SurveyID) return BadRequest();
            
            if (ModelState.IsValid)
            {
                repository.SaveSurvey(survey);
                return NoContent();
            }
            return BadRequest(ModelState);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(long id)
        {
            var survey = repository.Surveys.FirstOrDefault(s => s.SurveyID == id);
            if (survey == null) return NotFound();
            
            repository.DeleteSurvey(survey);
            return NoContent();
        }
    }
}