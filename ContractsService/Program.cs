using Microsoft.EntityFrameworkCore;
using ContractsService.Data;      
using ContractsService.Repositories;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Налаштування бази даних Contracts
builder.Services.AddDbContext<ContractsDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ContractsConnection")));

// Реєстрація репозиторію
builder.Services.AddScoped<IContractRepository, ContractRepository>();

// Реєстрація HttpClient для зв'язку з іншими мікросервісами
builder.Services.AddHttpClient("TeamsClient", client =>
{
    client.BaseAddress = new Uri("https://localhost:7001/");
});

builder.Services.AddHttpClient("PlayersClient", client =>
{
    client.BaseAddress = new Uri("https://localhost:7002/");
});

// --------------------------------------------------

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