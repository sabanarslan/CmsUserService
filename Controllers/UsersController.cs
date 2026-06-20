using CMSUserService.Application.Models;
using CMSUserService.Application.Models.Responses;
using CMSUserService.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace CMSUserService.Controllers
{
    [ApiController]
    [Route("users")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public async Task<ActionResult<List<QueryUserResponse>>> QueryUsers()
        {
            var users = await _userService.QueryUsers();
            return Ok(users);
        }

        [HttpPost]
        public async Task<ActionResult<CreateUserResponse>> CreateUser([FromBody] CreateUserRequest request)
        {
            var user = await _userService.CreateUser(request);
         
            return CreatedAtAction(nameof(GetUser), new { id = user.Id }, user);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<GetUserResponse>> GetUser(long id)
        {
            var user = await _userService.GetUser(id);
           
            return Ok(user);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<UpdateUserResponse>> Update(long id, [FromBody] UpdateUserRequest request)
        {
            var user = await _userService.UpdateUser(id, request);
            if (user is null)
            {
                return NotFound();
            }

            return Ok(user);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            await _userService.DeleteUser(id);
          
            return NoContent();
        }
    }
}
