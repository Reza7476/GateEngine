using GateEngine.API.Configurations.AutofacSettings;
using GateEngine.API.Configurations.ConnectionStrings;
using GateEngine.API.Configurations.HandlerExceptions;
using GateEngine.API.Configurations.Initializing;
using GateEngine.API.Configurations.JWT;
using GateEngine.API.Configurations.SwaggerSettings;
using GateEngine.Infrastructure.Persistence.DatabaseContext;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = ConnectionStringConfiguration
    .GetProjectConnectionString(
    builder.Environment.EnvironmentName,
    builder.Environment.ContentRootPath);


builder.Services.AddDbContext<AppDbContext>(options =>
options.UseNpgsql(connectionString));

builder.Services.AddControllers();

builder.Host.AddAutoFac();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerConfigurationGen();

builder.Services.AddJwtAuthentication(builder.Configuration,builder.Environment);

var app = builder.Build();

await DatabaseInitializer.InitializeAsync(app.Services);

app.UseCustomExceptionHandler();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
