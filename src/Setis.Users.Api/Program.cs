using Microsoft.EntityFrameworkCore;
using Setis.Users.Api.Middleware;
using Setis.Users.Application;
using Setis.Users.Infrastructure;
using Setis.Users.Infrastructure.Data;
using Setis.Users.Infrastructure.Seed;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new() { Title = "Setis Users API", Version = "v1" });
});

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

// Aplica migrations e seed opcional na inicialização
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<UsersDbContext>();
    var logger = services.GetRequiredService<ILogger<Program>>();

    await context.Database.MigrateAsync();
    await DataSeeder.SeedAsync(context, logger);
}

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment() || app.Environment.IsProduction())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Setis Users API v1");
        options.RoutePrefix = string.Empty;
    });
}

app.MapControllers();

app.Run();

// Expõe Program para testes de integração, se necessário
public partial class Program;
