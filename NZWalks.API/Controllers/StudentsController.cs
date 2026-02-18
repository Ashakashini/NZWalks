using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace NZWalks.API.Controllers
{
    //https://localhost:7111/api/Students
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        //GET:https://localhost:7111/api/Students
        [HttpGet]
        public IActionResult GetAllStudents()
        {
            string[] StudentsName = new string[] { "John", "Mark", "Asha", "Emile" };
            return Ok(StudentsName);

        }
    }
}
