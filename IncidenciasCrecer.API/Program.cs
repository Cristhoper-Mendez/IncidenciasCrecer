using System;
using IncidenciasCrecer.Datos.Persistencia;
using Microsoft.EntityFrameworkCore;
using IncidenciasCrecer.Negocio;
using IncidenciasCrecer.Datos;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddTransient<IncidenciaDAL>();
builder.Services.AddTransient<SeveridadesDAL>();
builder.Services.AddTransient<IncidenciaBLL>();

var connectionString = builder.Configuration.GetConnectionString("IncidenciasCrecer");

builder.Services.AddDbContext<IncidenciasCrecerDbContext>(options =>
{
    options.UseSqlServer(connectionString);
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
