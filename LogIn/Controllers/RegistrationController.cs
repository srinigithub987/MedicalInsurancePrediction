using LogIn.Application.Helper;
using LogIn.Entities.Models;
using LogIn.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LogIn.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class RegistrationController : ControllerBase
    {
        private readonly UserDBContext _context;

        public RegistrationController(UserDBContext context)
        {
            _context = context;
        }

        // GET: api/Registration
        [HttpGet(Name = "Registration")]
        public async Task<ActionResult<IEnumerable<User>>> GetRegistration()
        {
            return await _context.Users.ToListAsync();
           
        }

        // GET: api/Registration/5
        [HttpGet("{id}")]
        public async Task<ActionResult<User>> GetRegistration(int id)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
            {
                return NotFound();
            }

            return user;
        }

        // PUT: api/Registration/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutRegistrationCTO(int id, User user)
        {
            if (id != user.Id)
            {
                return BadRequest();
            }

            _context.Entry(user).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!RegistrationCTOExists(id))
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

        // POST: api/Registration
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<RegistrationCTO>> PostRegistrationCTO(RegistrationCTO registrationCTO)
        {
            var user = new User()
            {
                Username = registrationCTO.Username,
                Password = registrationCTO.Password
            };
            user.UserDetails = new UserDetails
            {
                UserId = user.Id,
                firstName = registrationCTO.firstName,
                lastName = registrationCTO.lastName,
                age = registrationCTO.age,
                isSmoker = registrationCTO.isSmoker,
                hasPreexistingConditions= registrationCTO.hasPreExistingConditions,
                PreExistingConditions = registrationCTO.preExistingConditionList,

                email = registrationCTO.Username,
                roles = registrationCTO.roles
            };
            user.Address = new Address
            {
                UserId = user.Id,
                street = registrationCTO.Street,
                city = registrationCTO.City,
                state = registrationCTO.State,
                zipcode = registrationCTO.ZipCode,
                country = registrationCTO.Country
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetRegistration", new { id = user.Id });
        }

        // DELETE: api/Registration/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRegistrationC(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool RegistrationCTOExists(int id)
        {
            return _context.Users.Any(e => e.Id == id);
        }
    }
}
