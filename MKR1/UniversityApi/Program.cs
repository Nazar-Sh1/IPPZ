using Microsoft.EntityFrameworkCore;
using UniversityApi.Data;

var builder = WebApplication.CreateBuilder(args);

// Підключення In-Memory БД
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("UniversityDb"));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();
app.Run();