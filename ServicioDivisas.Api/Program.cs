using ServicioDivisas.Aplicacion.Servicios;
using ServicioDivisas.Dominio.Interfaces;
using ServicioDivisas.Infraestructura.Repositorios;
using ServicioDivisas.Infraestructura.Servicios;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Rutas de los archivos JSON
var rutaTransacciones = Path.Combine(builder.Environment.ContentRootPath, "Datos", "transactions.json");
var rutaTiposCambio = Path.Combine(builder.Environment.ContentRootPath, "Datos", "rates.json");

// Repositorios
builder.Services.AddSingleton<IRepositorioTransacciones>(sp =>
    new RepositorioTransaccionesJson(rutaTransacciones));

builder.Services.AddSingleton<IRepositorioTiposCambio>(sp =>
    new RepositorioTiposCambioJson(rutaTiposCambio));

// Servicios
builder.Services.AddSingleton<IConvertidorDivisas, ConvertidorDivisas>();
builder.Services.AddScoped<IServicioTransacciones, ServicioTransacciones>();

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