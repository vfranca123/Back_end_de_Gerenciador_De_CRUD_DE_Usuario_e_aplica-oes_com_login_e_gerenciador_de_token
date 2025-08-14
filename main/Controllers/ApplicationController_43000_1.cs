using Api.Models.Application;
using Api.Models.Application.DTO_s;
using Api.service.CRUDs;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/43000/1")]
    public class ApplicationController_43000_1 : Controller
    {
        private readonly ApplicationService _applicationService;
        public ApplicationController_43000_1(ApplicationService applicationService)
        {
            _applicationService = applicationService;
        }

        [HttpPost()]
        public async Task<IActionResult> CreateApplication([FromBody] Application app)
        {
            if (app != null)
            {
                Console.WriteLine(app);
                Application createdApp = await _applicationService.CreateApplication(app);
                return Ok(createdApp);
            }
            return BadRequest(new { status = 400, message = "invalid Application data or data base error." });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteApplication(string id)
        {
            var app = await _applicationService.GetApplicationById(id);
            if (id == null || app == null)
            {
                return BadRequest(new { status = 400, message = "invalid Application data or data base error." });
            }
            await _applicationService.DeleteApplication(id);

            return Ok(new { status = 200, message = "Application deleted." });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetApplication(string id)
        {
            var app = await _applicationService.GetApplicationById(id);
            if (id == null || app == null)
            {
                return BadRequest(new { status = 400, message = "invalid Application data or data base error." });
            }
            

            return Ok(app);
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAllApplication()
        {
            var apps = await _applicationService.GetAllApplications();
            if (apps == null)
            {
                return BadRequest(new { status = 400, message = "invalid Application data or data base error." });
            }

            return Ok(apps);
        }

        [HttpPut("")]
        public async Task<IActionResult> UpdateApplication([FromBody] ApplicationUpdateDTO app)
        {                                       
            var test = await _applicationService.GetApplicationById(app.Id);
            if (app.Id == null || app == null || test == null)
            {
                return BadRequest(new { status = 400, message = "invalid Application data or data base error." });
            }
            string result = await _applicationService.UpdateApplication(app);

            if (result == "ok") return Ok(new { status = 200, message = "Application succefully updated" });

            else return BadRequest(new { status = 404, message = "Error updating Application." });
            
        }


    }
}
