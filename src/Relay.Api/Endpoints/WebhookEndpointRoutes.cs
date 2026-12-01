using Relay.Api.Endpoints.DTO;

namespace Relay.Api.Endpoints;

public static class WebhookEndpointRoutes
{
    private static readonly List<WebhookEndpoint> Endpoints = [];

    public static void MapWebhookEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/endpoints").WithTags("Webhook Endpoints");

        group.MapGet("/", (WebhookEndpointService service) =>
        {
            return Results.Ok(service.GetAll());
        });

        group.MapPost("/", (CreateEndpointRequest request, WebhookEndpointService service) =>
        {

            var endpoint = service.Create(request);

            return Results.Created(
                $"/api/endpoints/{endpoint.Id}",
                endpoint
            );
        });

        group.MapGet("/{id:guid}", (Guid id, WebhookEndpointService service) =>
        {
            var endpoint = service.GetById(id);

            if (endpoint is null)
            {
                return Results.NotFound();
            }

            return Results.Ok(endpoint);
        });

        group.MapPut("/{id:guid}", (Guid Id, UpdateEndpointRequest request, WebhookEndpointService service) =>
        {
            var updated = service.Update(Id, request);

            if (updated is null)
            {
                return Results.NotFound();
            }
            return Results.Accepted();
        });

        group.MapDelete("/{id:guid}", (Guid Id, WebhookEndpointService service) =>
        {
            var isDeleted = service.Delete(Id);

            if (isDeleted is null)
            {
                return Results.NotFound();
            }
            return Results.Accepted();
        });

    }
}
