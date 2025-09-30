
using ProxyAPI_MiniProje.Interfaces;
using ProxyAPI_MiniProje.Repositories;
using ProxyAPI_MiniProje.Services;using Microsoft.OpenApi.Models;


var builder = WebApplication.CreateBuilder(args);

// Controller desteði
builder.Services.AddControllers();

// Swagger (API dokümantasyonu)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Service ve Repository’leri DI container’a ekle
builder.Services.AddSingleton<IAircraftRepository, InMemoryAircraftRepository>();
builder.Services.AddScoped<IAircraftService, AircraftService>();

// Proxy API için HttpClientFactory
builder.Services.AddHttpClient();

// Ýstersen frontend testleri için CORS da ekleyelim
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// Swagger UI sadece development’ta aktif
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AllowFrontend"); // frontend izinleri

app.UseAuthorization();

app.MapControllers();

app.Run();
