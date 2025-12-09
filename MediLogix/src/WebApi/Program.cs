using MediLogix.src.Infrastructure;
using MediLogix.src.Infrastructure.Persistence.Database;
using MediLogix.src.Modules.Audit;
using MediLogix.src.Modules.Compliance;
using MediLogix.src.Modules.DeviceManagement;
using MediLogix.src.Modules.EmployeeManagement;
using MediLogix.src.Modules.IdentityAccess;
using MediLogix.src.Shared.CQRS.Behaviors;
using MediLogix.src.WebApi.Extensions;
using MediLogix.src.WebApi.Middleware;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddEventBus(builder.Configuration);

builder.Services.AddJwtAuthentication(builder.Configuration);

builder.Services.AddSwaggerDocumentation();

builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(Program).Assembly);
    cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
});

builder.Services.AddValidatorsFromAssembly(typeof(Program).Assembly);
builder.Services.AddAutoMapper(typeof(Program).Assembly);

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddDeviceManagement();
builder.Services.AddEmployeeManagement();
builder.Services.AddIdentityAccess();
builder.Services.AddCompliance();
builder.Services.AddAudit();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<MediLogixDbContext>();
        app.Logger.LogInformation("Applying database migrations...");
        context.Database.Migrate();
        app.Logger.LogInformation("Database migrations applied successfully.");
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "An error occurred while migrating the database.");
        throw;
    }
}

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment() || app.Environment.EnvironmentName == "Docker")
{
    app.UseSwaggerDocumentation();
}

app.UseCors();

app.UseHttpsRedirection();

app.UseJwtValidation();

app.UseAuthentication();
app.UseAuthorization();

app.UseActivityLogging();

app.MapControllers();

app.UseDeviceManagement();
app.UseEmployeeManagement();
app.UseCompliance();
app.UseAudit();

app.MapGet("/api/health", () => Results.Ok(new
{
    Status = "Healthy",
    Timestamp = DateTime.UtcNow,
    Environment = app.Environment.EnvironmentName
}))
.WithName("HealthCheck")
.WithTags("Health");

app.Logger.LogInformation("MediLogix API started successfully");

app.Run();