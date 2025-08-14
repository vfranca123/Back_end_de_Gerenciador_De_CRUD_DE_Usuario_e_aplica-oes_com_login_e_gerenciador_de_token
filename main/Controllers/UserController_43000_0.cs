using Api.Models.User;
using Api.Models.User.DTOS_s;
using Api.Service.CRUDs;
using Microsoft.AspNetCore.Mvc;


namespace Api.Controllers
{
    [ApiController]
    [Route("api/43000/0")]
    public class UserController_43000_0 : Controller
    {
        private readonly UserCrudService _UserCrudService;
     
        public UserController_43000_0(UserCrudService userCrudService)
        {
            _UserCrudService = userCrudService;
        }


        [HttpPost()]
        public async Task<IActionResult> RegisterUser([FromBody] User user)
        {


            if (user != null)
            {
                Console.WriteLine(user);
                User userCreated = await _UserCrudService.CreateUser(user);
                return Ok(userCreated);
            }
            
            
            return BadRequest(new { status = 400, message = "invalid data" });
        }

        
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(string id)
        {
            var user = await _UserCrudService.GetUserById(id);
            if (id == null || user == null)
            {
                return BadRequest(new { status = 400, message = "invalid user data." });
            }

            await _UserCrudService.DeleteUser(id);

            return Ok(new { status = 200, message = "User deleted." });
        }
        

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUser(string id)
        {
            if (id == null)
            {
                return BadRequest(new { status = 400, message = "invalid user data." });
            }
            var user = await _UserCrudService.GetUserById(id);
            if (user == null) return NotFound(new { status = 404, message = "User was not found." });

            return Ok(user);
        }

        [HttpGet("All")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _UserCrudService.GetAllUsers();
            if (users == null || users.Count == 0)
            {
                return NotFound(new { status = 404, message = "No users found." });
            }
            return Ok(users);
        }

        [HttpPut("")]
        public async Task<IActionResult> UpdateUser([FromBody] UserUpdateDTO user)
        {
            var test = await _UserCrudService.GetUserById(user.Id);
            if (user.Id == null || user == null || test == null)
            {
                return BadRequest(new { status = 400, message = "invalid user data." });
            }
            string result = await _UserCrudService.UpdateUser(user);

            if(result == "ok") return Ok(new { status = 200, message = "User succefully updated" });
            else return BadRequest(new { status = 404, message = "Error updating user." });
        }
    }
}
