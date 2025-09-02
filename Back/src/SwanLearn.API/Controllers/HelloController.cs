using Microsoft.AspNetCore.Mvc;

namespace SwanLearn.AddControllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HelloController : ControllerBase
    {

        [HttpGet]
        public IActionResult GetHello()
        {
            return Ok("Olá, mundo! Sua API está funcionando");
        }
    }
}