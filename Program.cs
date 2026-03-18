using _20241930068_AlvinAmaya_WebApiPacientesExamen.Features;
using _20241930068_AlvinAmaya_WebApiPacientesExamen.Infrastructure.Database;
using _20241930068_AlvinAmaya_WebApiPacientesExamen.Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<PacientesDBContex>(
    options => options.UseNpgsql(builder.Configuration.GetConnectionString("MyConnection")));

builder.Services.AddScoped<PacientesRepository>();
builder.Services.AddScoped<PacientesAppService>();
builder.Services.AddScoped<PacientesDomainService>();

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
