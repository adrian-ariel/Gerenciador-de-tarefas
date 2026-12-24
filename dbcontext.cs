using Microsoft.EntityFrameworkCore;
using keys;
namespace bank
{
    public class DBcontext : DbContext {
        //dbsets

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql(Db.Supa);
        }
    }
}