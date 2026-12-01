namespace Relay.Api.Endpoints;

public static class WebhookEndpointRoutes
{
    private static readonly List<WebhookEndpoint> Endpoints = [];

    public static void MapWebhookEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/endpoints").WithTags("Webhook Endpoints");

        group.MapGet("/", () =>
        {
            return Results.Ok(Endpoints);
        });

        group.MapPost("/", (CreateEndpointRequest request) =>
        {
            var endpoint = new WebhookEndpoint { Name = request.Name, Url = request.Url };

            Endpoints.Add(endpoint);

            return Results.Created(
                $"/api/endpoints/{endpoint.Id}",
                endpoint
            );
        });

        group.MapGet("/{id:guid}", (Guid id) =>
        {
            var endpoint = Endpoints.FirstOrDefault(endpoint => endpoint.Id == id);

            if (endpoint is null)
            {
                return Results.NotFound();
            }

            return Results.Ok(endpoint);
        });

    }
}
