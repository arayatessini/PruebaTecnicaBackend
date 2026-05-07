using PruebaTecnicaBackend.Application.Interfaces;
using PruebaTecnicaBackend.Application.Services;
using PruebaTecnicaBackend.Domain.Entities;
using PruebaTecnicaBackend.Domain.Interfaces;
using PruebaTecnicaBackend.Infraestructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<IContactRepository, InMemContactRepository>();
builder.Services.AddScoped<IContactService, ContactService>();
builder.Services.AddControllers();

var app = builder.Build();

// Registro del middleware global
app.UseMiddleware<PruebaTecnicaBackend.Middleware.ExceptionMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

// Contactos de prueba para probar los métodos de la API
var repo = app.Services.CreateScope().ServiceProvider.GetRequiredService<IContactRepository>();
await repo.AddAsync(new Contacto { Id = 1, Nombre = "Prueba Inicial", Telefono = "123456789" });
await repo.AddAsync(new Contacto { Id = 2, Nombre = "Segunda Prueba", Telefono = "987654321" });

app.Run();

