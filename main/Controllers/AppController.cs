using Api.Models.User;
using Api.Models.User.DTOS_s;
using Api.Service;
using Api.Service.CRUDs;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;


namespace Api.Controllers
{
    [ApiController]
    [Route("api/43000")]
    public class AppController : Controller
    {

        private readonly UserCrudService _UserCrudService;
        private readonly TokenService _TokenService;
        public AppController(UserCrudService userCrudService, TokenService tokenService)
        {
            _TokenService = tokenService;
            _UserCrudService = userCrudService;
        }
        [HttpPost("login")]
        public async Task<ActionResult> Login([FromBody] UserLoginDTO user)
        {

            var possible_user = await _UserCrudService.GetUserByEmail(user.Email);

            if (possible_user == null) return NotFound(new { status = 404, message = "User not found." });

            else
            {
                if (new PasswordHasher<User>().VerifyHashedPassword(possible_user, possible_user.password, user.Password) == PasswordVerificationResult.Failed)
                {
                    return Unauthorized(new { status = 401, message = "Invalid password." });
                }
                else
                {
                    if (user.RemanberMe)
                    {
                        var rememberMeToken = _TokenService.CreateToken(possible_user, 3);
                        return Ok(new { possible_user, token = rememberMeToken });
                    }
                    var normalToken = _TokenService.CreateToken(possible_user, 1);
                    return Ok(new { possible_user, token = normalToken });
                }
            }
        }


        
    }
}
