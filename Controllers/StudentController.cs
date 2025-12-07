using Microsoft.AspNetCore.Mvc;

namespace Lab1WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        [HttpGet("greeting")]
        public IActionResult GetGreeting()
        {
            string firstName = "Yelyzaveta";
            string lastName  = "Rabada";
            return Ok($"Привіт! Мене звати {firstName} {lastName}.");
        }

        [HttpGet("time")]
        public IActionResult GetCurrentTime()
        {
            return Ok(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
        }

        [HttpGet("random")]
        public IActionResult GetRandomNumber()
        {
            int value = Random.Shared.Next(0, 101);
            return Ok(value);
        }
    }
}
