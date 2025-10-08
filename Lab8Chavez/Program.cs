// Program.cs

// 1. Usings necesarios para que el proyecto reconozca las clases
using Microsoft.EntityFrameworkCore;
using Lab8Chavez.Models;       // Para AppDbContext y las clases de modelo (Product, Client, etc.)
using Lab8Chavez.Repositories;  // Para las interfaces y clases de repositorio

var builder = WebApplication.CreateBuilder(args);

// 2. Configuración de la Inyección de Dependencias
// -----------------------------------------------------------------------------

// Registrar el DbContext para que la aplicación sepa cómo conectarse a la BD
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Registrar los repositorios para que los controladores puedan usarlos
// Cuando un controlador pida un 'IProductRepository', se le dará un 'ProductRepository'
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IClientRepository, ClientRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
// Nota: No es estrictamente necesario registrar el IGenericRepository si solo vas a usar los específicos.

// -----------------------------------------------------------------------------

// Servicios estándar para una Web API (Swagger, Controladores, etc.)
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 3. Configuración del Pipeline de Solicitudes HTTP
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();