using Microsoft.EntityFrameworkCore;
using bank;
var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://0.0.0.0:8000");
builder.Services.AddControllers();
builder.Services.AddDbContext<bank.DBcontext>();
var app = builder.Build();
app.UseDefaultFiles();
app.UseStaticFiles();


app.MapControllers();

app.Run();

