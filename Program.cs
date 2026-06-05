using Microsoft.EntityFrameworkCore;
using MyApi.Data;
using MyApi.Controllers;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<DBcontext>(options =>options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Tambahkan Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Registrasi controller
builder.Services.AddControllers();

var app = builder.Build();

// Use Swagger
app.UseSwagger();
app.UseSwaggerUI();

// Use Controller
app.MapControllers();

app.Run();