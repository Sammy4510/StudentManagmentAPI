using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace StudentManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetStudents()
        {
            return Ok("Welcome to the Student Management API - Version 2");

        }

        [HttpGet("details")]
        public IActionResult GetDetails()
        {
            return Ok("New Student Details API");
        }
    }

}
