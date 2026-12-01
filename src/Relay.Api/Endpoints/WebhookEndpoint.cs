namespace Relay.Api.Endpoints;

public class WebhookEndpoint
{

    public Guid Id { get; set; } = Guid.NewGuid();

    public required string Name { get; set; }

    public required string Url { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
