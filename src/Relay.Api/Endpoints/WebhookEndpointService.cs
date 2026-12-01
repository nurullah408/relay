namespace Relay.Api.Endpoints;

using Relay.Api.Endpoints.DTO;

public class WebhookEndpointService
{
    private readonly List<WebhookEndpoint> _endpoints = [];

    public List<WebhookEndpoint> GetAll()
    {
        return _endpoints;
    }

    public WebhookEndpoint? GetById(Guid Id)
    {
        return _endpoints.FirstOrDefault((endpoint) => endpoint.Id == Id);
    }

    public WebhookEndpoint Create(CreateEndpointRequest request)
    {
        var endpoint = new WebhookEndpoint { Name = request.Name, Url = request.Url };

        _endpoints.Add(endpoint);

        return endpoint;
    }

    public WebhookEndpoint? Update(Guid Id, UpdateEndpointRequest request)
    {
        var found = _endpoints.FirstOrDefault((endpoint) => endpoint.Id == Id);

        if (found is null)
        {
            return null;
        }

        found.Name = request.Name;
        found.Url = request.Url;

        return found;
    }

    public bool? Delete(Guid Id)
    {
        var index = _endpoints.FindIndex((endpoint) => endpoint.Id == Id);

        if (index == -1)
        {
            return null;
        }
        return _endpoints.Remove(_endpoints[index]);
    }
}
