using ECommerce.API.Middleware;
using ECommerce.Application;
using ECommerce.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Katman DI kayıtları
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title = "E-Ticaret API",
        Version = "v1",
        Description = "Clean Architecture .NET 9 E-Ticaret Projesi"
    });
});

var app = builder.Build();

// Merkezi hata yönetimi middleware'i — her zaman ilk sıraya alınır
app.UseMiddleware<HataYonetimMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "E-Ticaret API v1"));
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
