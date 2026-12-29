# Gerenciador de tarefas · API

Backend em ASP.NET Core (.NET 10) para um gerenciador de tarefas. O contexto do Entity Framework Core contém usuários e tarefas, e `Controllers.cs` implementa o cadastro de usuários.

## Configuração

O projeto usa PostgreSQL com Npgsql. `dbcontext.cs` espera que a configuração local `keys.Db.Supa` forneça a conexão. Essa configuração é uma dependência do clone público. Guarde o valor de conexão fora do repositório.

## Estrutura

- `Program.cs` configura a aplicação.
- `Controllers.cs` contém o controlador HTTP.
- `Entitys/` contém as entidades de usuário e tarefa.

[Interface do gerenciador de tarefas](https://github.com/adrian-ariel/Gerenciador-de-tarefas-front)
