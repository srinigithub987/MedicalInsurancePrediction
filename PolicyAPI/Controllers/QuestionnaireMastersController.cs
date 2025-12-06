using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PolicyApi.Entity.Interfaces;
using PolicyApi.Entity.Models;
using PolicyApi.Infrasructure.Data;

namespace PolicyApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class QuestionnaireMasterController : ControllerBase
    {

        private readonly IGenericRepository<QuestionnaireMaster> _quesMastRepository;
        public QuestionnaireMasterController(IGenericRepository<QuestionnaireMaster> quesMastRepository)
        {
            _quesMastRepository = quesMastRepository;
        }
           
        // GET: api/QuestionnaireMasters
        [HttpGet(Name = "QuestionnaireMaster")]
        public async Task<ActionResult<IEnumerable<QuestionnaireMaster>>> GetQuestionnaireMasters()
        {
            return Ok(await _quesMastRepository.GetAllAsync()); 
        }

        // GET: api/QuestionnaireMasters/5
        [HttpGet("{id}")]
        public async Task<ActionResult<QuestionnaireMaster>> GetQuestionnaireMaster(int id)
        {
            var questionnaireMaster = await _quesMastRepository.GetById(id);

            if (questionnaireMaster == null)
            {
                return NotFound();
            }

            return questionnaireMaster;
        }

        // PUT: api/QuestionnaireMasters/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutQuestionnaireMaster(int id, QuestionnaireMaster questionnaireMaster)
        {
            if (id != questionnaireMaster.Id)
            {
                return BadRequest();
            }

            _quesMastRepository.Update(questionnaireMaster);

            try
            {
                await _quesMastRepository.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!QuestionnaireMasterExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/QuestionnaireMaster
        [HttpPost("Submit")]
        public IActionResult PostQuestionnaireMaster([FromBody] QuestionnaireMaster questionnaireMaster)
        {
           _quesMastRepository.Add(questionnaireMaster);
           _quesMastRepository.SaveChangesAsync();

            return CreatedAtAction("GetQuestionnaireMaster", new { id = questionnaireMaster.Id }, questionnaireMaster);
        }

        // DELETE: api/QuestionnaireMasters/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteQuestionnaireMaster(int id)
        {
            var questionnaireMaster = await _quesMastRepository.GetById(id);
            if (questionnaireMaster == null)
            {
                return NotFound();
            }

            _quesMastRepository.Delete(questionnaireMaster);
            await _quesMastRepository.SaveChangesAsync();

            return NoContent();
        }

        private bool QuestionnaireMasterExists(int id)
        {
            return _quesMastRepository.GetAll().Any(e => e.Id == id);
        }
    }
}
