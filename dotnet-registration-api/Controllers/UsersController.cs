using dotnet_registration_api.Data.Entities;
using dotnet_registration_api.Data.Models;
using dotnet_registration_api.Services;
using Microsoft.AspNetCore.Mvc;

namespace dotnet_registration_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        public UsersController(IUserService userService)
        {
            _userService = userService;
        }
        [HttpPost("login")]
        public async Task<ActionResult<User>> Login([FromBody]LoginRequest model)
        {
            if (ModelState.IsValid)
            {
                return await _userService.Login(model);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("register")]
        public async Task<ActionResult<User>> Register([FromBody]RegisterRequest model)
        {
            if (ModelState.IsValid)
            {
                return await _userService.Register(model);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<User>>> GetAll()
        {
            return await _userService.GetAll();
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<User>> GetById(int id)
        {
            if (id <= 0)
            {
                return BadRequest("Invalid user ID");
            }
            else
            {
                var user = await _userService.GetById(id);
                if (user == null)
                {
                    return NotFound();
                }
                return user;
            }
        }
        [HttpPut("{id}")]
        public async Task<ActionResult<User>> Update(int id, [FromBody]UpdateRequest model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var updatedUser = await _userService.Update(id, model);
                    return updatedUser;
                }
                catch (KeyNotFoundException)
                {
                    throw new KeyNotFoundException("User not found");
                    //return NotFound();
                }
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            if (id <= 0)
            {
                return BadRequest("Invalid user ID");
            }
            var user = await _userService.GetById(id);
            if (user == null)
            {
                throw new KeyNotFoundException("User not found");
                //return NotFound();
            }
            await _userService.Delete(id);
            return NoContent();
        }
    }
}
