using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BC = BCrypt.Net.BCrypt;
using bank;
using Entity;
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
        public async Task<bool> DuplicateNames(string Name) //false para duplicado
        {
            bool Verificar = await _context.UsuariosG.AnyAsync(x=>x.Nome==Name);
            if (Verificar){return false;}
            return true;
            
        }
       

        [HttpPost("Cadastro")]
        public async Task<IActionResult> Criar(User Usuario)
        {
            Usuario.Nome = Usuario.Nome.Trim();
            if (String.IsNullOrWhiteSpace(Usuario.Nome)){return BadRequest("Nome em branco ou com espaços não são aceitos.");}
            if (Usuario.Nome.Length > 10){return BadRequest("Nome com muitos caracteres");} //consertar mensagems de BadRequest etc depois
            bool Verificar = await DuplicateNames(Usuario.Nome);
            if (!Verificar){return BadRequest("Nome já usado por outro usuario");}
            Usuario.Email=null; // no cadastro nao são enviados emails depois trocamos isso
            if (String.IsNullOrWhiteSpace(Usuario.Senha)){return BadRequest("Senha em branco ou com espaços não são aceitos.");}
            if (Usuario.Senha.Length<=7){return BadRequest("A senha deve ter no mínimo 8 caracteres.");}
            string SenhaHash = BC.HashPassword(Usuario.Senha);
            Usuario.Senha = SenhaHash;
            //salvar banco
            await _context.UsuariosG.AddAsync(Usuario);
            await _context.SaveChangesAsync();
            return Ok(Usuario);
        }
    }
}