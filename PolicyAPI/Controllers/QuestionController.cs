using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PolicyApi.Entity.Interfaces;
using PolicyApi.Entity.Models;
using PolicyApi.Helper;
using PolicyApi.Infrasructure.Data;
using System.Text.Json;


using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace PolicyApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class QuestionController : ControllerBase
    {
       
        private readonly IGenericRepository<Questionnaire> _genericRepository;
        private readonly IGenericRepository<PolicySuggession> _repoSuggession;
        public QuestionController(
            IGenericRepository<Questionnaire> genericRepository,
            IGenericRepository<PolicySuggession> repoSuggession)
        {
            this._genericRepository = genericRepository;
            this._repoSuggession = repoSuggession;
        }   

        // GET: api/Question
        [HttpGet(Name ="Question")]
        public async Task<ActionResult<IEnumerable<Questionnaire>>> GetQuestion()
        {
            return Ok(await _genericRepository.GetAllAsync());
        }

        // GET: api/Question/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Questionnaire>> GetQuestionnaire(int id)
        {
            var questionnaire = await _genericRepository.GetById(id);

            if (questionnaire == null)
            {
                return NotFound();
            }
            return questionnaire;
        }

        

        // PUT: api/Question/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutQuestionnaire(int id, Questionnaire questionnaire)
        {
            if (id != questionnaire.Id)
            {
                return BadRequest();
            }
            _genericRepository.Update(questionnaire);
            try
            {
                await _genericRepository.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                
            }

            return NoContent();
        }

        [HttpPost("Submit")]
        public IActionResult PostQuestion([FromBody] List<QuestionResponseDto> responses)
        {     
            var subjectId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
          
            if (string.IsNullOrEmpty(subjectId))
            {
                return Unauthorized("User ID claim not found.");
            }
            var userInput = TransformJsonData.ProcessData(responses);

            var userQ = _genericRepository.AddAsync(new Questionnaire
            {
                UserId = subjectId,
                QuestionSchemaJson = JsonSerializer.Serialize(responses),
                CreatedDate = DateTime.Now
            });

            var policySuggestionCreate = new PolicySuggession()
            {

                QuesId = userQ.Result.Id,
                Name = userInput.Name,
                Age = userInput.Age,
                Smoker = userInput.Smoker,
                Dependents = userInput.Numberofdependents,
                PreExistingConditions = userInput.Preexistingcondition,
                PreConditions = userInput.ConditionsList,
                CovPoints = 0,
                CoverageType = userInput.Coveragetype,
                EstimatedPremium = userInput.EstimatedPremium,
                InsuranceTypeSuggested = userInput.InsuranceTypeSuggested
            };
            var policySuggession = _repoSuggession.AddAsync(policySuggestionCreate);

            return Ok(policySuggession);
        }

        // DELETE: api/Question/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteQuestionnaire(int id)
        {
            var questionnaire = await _genericRepository.GetById(id);
            if (questionnaire == null)
            {
                return NotFound();
            }

            _genericRepository.Delete(questionnaire);
            
            await _genericRepository.SaveChangesAsync();

            return NoContent();
        }
    }
}
