using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PolicyApi.Entity.Interfaces;
using PolicyApi.Entity.Models;
using PolicyApi.Helper;
using PolicyApi.Infrasructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace PolicyApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PolicySuggessionsController : ControllerBase
    {
        private readonly PolicyDbContext _context;
        private readonly IGenericRepository<PolicySuggession> _repository;

        public PolicySuggessionsController(PolicyDbContext context, IGenericRepository<PolicySuggession> repository)
        {
            _context = context;
            _repository = repository;
        }

        // GET: api/PolicySuggessions
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PolicySuggession>>> GetPolicySuggestions()
        {
            return await _context.PolicySuggestions.ToListAsync();
        }

        // GET: api/PolicySuggessions/5
        [HttpGet("{id}")]
        public async Task<ActionResult<PolicySuggession>> GetPolicySuggession(int id)
        {
            var policySuggession = await _context.PolicySuggestions.FindAsync(id);

            if (policySuggession == null)
            {
                return NotFound();
            }

            return policySuggession;
        }

        // PUT: api/PolicySuggessions/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPolicySuggession(int id, PolicySuggession policySuggession)
        {
            if (id != policySuggession.Id)
            {
                return BadRequest();
            }

            _context.Entry(policySuggession).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PolicySuggessionExists(id))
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

        // POST: api/PolicySuggessions
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<PolicySuggession>> PostPolicySuggession(PolicySuggession policySuggession)
        {
            _context.PolicySuggestions.Add(policySuggession);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetPolicySuggession", new { id = policySuggession.Id }, policySuggession);
        }

       
        // DELETE: api/PolicySuggessions/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePolicySuggession(int id)
        {
            var policySuggession = await _context.PolicySuggestions.FindAsync(id);
            if (policySuggession == null)
            {
                return NotFound();
            }

            _context.PolicySuggestions.Remove(policySuggession);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool PolicySuggessionExists(int id)
        {
            return _context.PolicySuggestions.Any(e => e.Id == id);
        }
    }
}
