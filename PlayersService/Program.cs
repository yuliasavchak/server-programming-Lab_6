using Microsoft.EntityFrameworkCore;
using PlayersService.Data;       
using PlayersService.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 1. Реєстрація контексту бази даних
builder.Services.AddDbContext<PlayersDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("PlayersConnection")));

// 2. Реєстрація репозиторію для гравців
builder.Services.AddScoped<IPlayerRepository, PlayerRepository>();

// -------------------------------------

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