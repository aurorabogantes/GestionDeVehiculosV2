using GestionDePersonas.SI;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();




//var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

//builder.Services.AddDbContext<GestionDePersonas.DA.DBContexto>(options =>
//    options.UseSqlServer(connectionString));

builder.Services.AddDbContext<GestionDePersonas.DA.DBContexto>(options =>
    options.UseInMemoryDatabase("VehiculosDB"));

builder.Services.AddScoped<GestionDePersonas.BL.IVehiculoRepository, GestionDePersonas.DA.VehiculoRepository>();
builder.Services.AddScoped<GestionDePersonas.BL.IAdministradorDeVehiculos, GestionDePersonas.BL.AdministradorDeVehiculos>();
builder.Services.AddScoped<GestionDePersonas.BL.ICarroRepository, GestionDePersonas.DA.CarroRepository>();
builder.Services.AddScoped<GestionDePersonas.BL.IAdministradorDeCarros, GestionDePersonas.BL.AdministradorDeCarros>();



var app = builder.Build();

//// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
    app.UseSwagger();
    app.UseSwaggerUI();
//}


app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();


//app.UseMiddleware<ApiKeyMiddleware>();

app.Run();
