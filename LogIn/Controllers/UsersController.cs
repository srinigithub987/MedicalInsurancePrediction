using LogIn.Entities.Interfaces;
using LogIn.Entities.Models;
using LogIn.Infrastructure.Data;
using LogIn.Infrastructure.Repository;
using LogIn.Infrastructure.Services;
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
    public class UsersController : ControllerBase
    {
        private readonly ITokenService _tokenService;
        private readonly IGenericRepository<User> _userRepo;
        public UsersController(ITokenService tokenService,IGenericRepository<User> userRepo)
        {
            _tokenService=tokenService;
            _userRepo = userRepo;
        }         


        [HttpPost("login")]
        public IActionResult Login([FromBody] Credentials creds)
        {
            var user = GetUserByCredentials(creds.Username, creds.Password);

            if (creds is null || creds.Username != user.Username || creds.Password != user.Password)
            {
                return Unauthorized(new { message = "Invalid credentials" });
            }

            var token = _tokenService.GenerateToken(creds.Username);
            return Ok(new { access_token = token, token_type = "Bearer", expires_in_minutes = 60 });
            return Ok();
        }

        [HttpGet("GetUserByCredentials")]
        private User GetUserByCredentials(string email, string password)
        {
            return _userRepo.GetSingleByCondition(
                user => user.Username == email && user.Password == password);
        }


        [HttpGet("UserExists")]
        private bool UserExists(int id)
        {
            var userStat = _userRepo.GetById(id);
            if (userStat != null)
            {
                return true;
            }
            return false;
        }
    }
}
