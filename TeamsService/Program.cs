using Microsoft.EntityFrameworkCore;
using TeamsService.Data;         
using TeamsService.Repositories;

var builder = WebApplication.CreateBuilder(args);


// Налаштування підключення до БД
builder.Services.AddDbContext<TeamsDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("TeamsConnection")));

// Реєстрація репозиторію
builder.Services.AddScoped<ITeamRepository, TeamRepository>();

// ---------------------------

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();