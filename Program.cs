using Microsoft.EntityFrameworkCore;
using bank;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddDbContext<bank.DBcontext>();
var app = builder.Build();


app.MapControllers();

app.Run();

