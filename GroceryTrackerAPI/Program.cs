using Microsoft.EntityFrameworkCore;
using TaskApp.DAL;
using TaskApp.Service;

var builder = WebApplication.CreateBuilder(args);

// DB
builder.Services.AddDbContext<TaskApplicationContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Services
builder.Services.AddScoped<JwtService>();
builder.Services.AddScoped<IGroceryService, GroceryService>(); // ✅ THIS LINE IS MUST

// Controllers
builder.Services.AddControllers();

var app = builder.Build();

app.UseAuthorization();

app.MapControllers();

app.Run();