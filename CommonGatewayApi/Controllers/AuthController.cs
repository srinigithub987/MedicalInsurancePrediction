using CommonGatewayApi.Entities.Interfaces;
using CommonGatewayApi.Entities.Model;
using CommonGatewayApi.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace CommonGatewayApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
       private readonly IGenericRepository<User> _userRepository;
        private readonly ITokenService _tokenService;
        public AuthController(IGenericRepository<User> genericRepository, ITokenService tokenService)
        {
            _userRepository = genericRepository;
            _tokenService = tokenService;
        }


        // POST api/<AuthController>
        [HttpPost]
        public IActionResult Post([FromBody] UserDTO cred)
        {
            var token = "";
            if (_userRepository.GetSingleByCondition(u => u.Username == cred.Username && u.Password == cred.Password) != null)
            {
                token = _tokenService.GenerateToken(cred.Username);
            }
            else
            {
                return Unauthorized(new { message = "Invalid Credentials" });
            }

            return Ok(new { access_token = token, token_type = "Bearer", expires_in_minutes = 60 });
        }

       
    }
}
