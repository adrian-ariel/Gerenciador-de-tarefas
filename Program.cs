var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
//add dbcontext
var app = builder.Build();


app.MapControllers();

app.Run();

