using System.Text.Json;
using MediLogix.src.Infrastructure.Persistence.Database;
using MediLogix.src.Modules.Audit.Core.Entities;
using MediLogix.src.Shared.Events;

namespace MediLogix.src.Modules.Audit.Core.EventHandlers.Integration;

public class UniversalIntegrationEventHandler<TEvent> : IIntegrationEventHandler<TEvent>
    where TEvent : IIntegrationEvent
{
    private readonly IDbContextFactory<MediLogixDbContext> _contextFactory;
    private readonly ILogger<UniversalIntegrationEventHandler<TEvent>> _logger;

    public UniversalIntegrationEventHandler(
        IDbContextFactory<MediLogixDbContext> contextFactory,
        ILogger<UniversalIntegrationEventHandler<TEvent>> logger)
    {
        _contextFactory = contextFactory;
        _logger = logger;
    }

    public async Task Handle(TEvent @event, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Audit: Logging integration event {EventType} with ID {EventId}",
            @event.EventType,
            @event.EventId);

        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        var eventData = JsonSerializer.Serialize(@event, new JsonSerializerOptions
        {
            WriteIndented = false
        });

        var sourceModule = ExtractSourceModule(@event.EventType);
        var action = ExtractAction(@event.EventType);
        var entityId = ExtractEntityId(@event);
        var entityType = ExtractEntityType(@event.EventType);

        var auditLog = new AuditLog
        {
            Id = Guid.NewGuid(),
            EventType = @event.EventType,
            EventData = eventData,
            SourceModule = sourceModule,
            EntityId = entityId,
            EntityType = entityType,
            Action = action,
            Timestamp = @event.CreatedAt,
        };

        await context.Set<AuditLog>().AddAsync(auditLog, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Audit: Successfully logged event {EventType} to audit trail",
            @event.EventType);
    }

    private string? ExtractSourceModule(string eventType)
    {
        if (eventType.Contains("Device"))
            return "DeviceManagement";
        if (eventType.Contains("Employee"))
            return "EmployeeManagement";
        if (eventType.Contains("User") || eventType.Contains("Role"))
            return "IdentityAccess";
        if (eventType.Contains("Verification") || eventType.Contains("Report"))
            return "Compliance";

        return "Unknown";
    }

    private string? ExtractAction(string eventType)
    {
        if (eventType.Contains("Created") || eventType.Contains("Registered"))
            return "Create";
        if (eventType.Contains("Updated"))
            return "Update";
        if (eventType.Contains("Deleted"))
            return "Delete";
        if (eventType.Contains("Completed"))
            return "Complete";
        if (eventType.Contains("Scheduled"))
            return "Schedule";
        if (eventType.Contains("Assigned"))
            return "Assign";

        return "Event";
    }

    private Guid? ExtractEntityId(TEvent @event)
    {
        var properties = typeof(TEvent).GetProperties();
        var idProperty = properties.FirstOrDefault(p =>
            p.Name.EndsWith("Id") &&
            p.PropertyType == typeof(Guid));

        if (idProperty != null)
        {
            var value = idProperty.GetValue(@event);
            if (value is Guid guidValue)
            {
                return guidValue;
            }
        }

        return null;
    }

    private string? ExtractEntityType(string eventType)
    {
        var parts = eventType.Replace("IntegrationEvent", "")
            .Replace("Created", "")
            .Replace("Updated", "")
            .Replace("Deleted", "")
            .Replace("Completed", "")
            .Replace("Scheduled", "")
            .Replace("Assigned", "")
            .Trim();

        return string.IsNullOrEmpty(parts) ? null : parts;
    }
}
