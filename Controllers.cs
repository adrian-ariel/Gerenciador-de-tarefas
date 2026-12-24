using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using bank;
using keys;
namespace ControllersMvc
{
    [ApiController]
    [Route("api/[controller]")]
    public class Rotas : ControllerBase
    {
        private readonly DBcontext _context;
        public Rotas (DBcontext contexto)
        {
            _context =  contexto;
        } 
        //usado para nao fazer await using var db = new DBcontext(options)

        [HttpGet("teste")]
        public async Task<IActionResult> testando()
        {
            return Ok("FOI");
        }
    }
}