using Microsoft.AspNetCore.Mvc;
namespace ControllersMvc
{
    [ApiController]
    [Route("api/[controller]")]
    public class Rotas : ControllerBase
    {
        [HttpGet("teste")]
        public async Task<IActionResult> testando()
        {
            return Ok("FOI");
        }
    }
}