using System.ComponentModel.DataAnnotations;

namespace Entity
{
    public class Tarefa
    {
        [Key]
        public int Id {get;set;}
        public required int UserId {get;set;}
        public required string Titulo {get;set;}
        public string? Observacao {get;set;}
        public required string Status {get;set;} //baixo medio alto
    }
}
