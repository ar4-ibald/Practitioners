using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using Practitioners.Api.Kafka;
using Practitioners.Api.Services;
using Practitioners.Api.Data;
using Practitioners.Data;
using Microsoft.AspNetCore.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Practitioner Service API",
        Version = "v1",
        Description = "FHIR R5-compatible Practitioner directory"
    });
});

builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddMemoryCache();
builder.Services.AddScoped<IPractitionerService, PractitionerService>();
builder.Services.AddSingleton<KafkaProducer>();

var app = builder.Build();

// Миграции + сиды при старте
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
    await DbSeeder.SeedAsync(db);
}

app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
app.Run();