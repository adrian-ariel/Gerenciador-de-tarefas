using Microsoft.EntityFrameworkCore;
using keys;
using Entity;
namespace bank
{
    public class DBcontext : DbContext {
        //dbsets
        public DbSet<Tarefa> Tarefas {get;set;}
        public DbSet<User> UsuariosG {get;set;}
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql(Db.Supa);
        }
    }
}