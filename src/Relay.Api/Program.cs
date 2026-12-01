using Relay.Api.Endpoints;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<WebhookEndpointService>();
// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapWebhookEndpoints();

app.UseHttpsRedirection();


app.MapGet("/", () => "Relay is running!")
.WithName("Relay");

app.Run();
