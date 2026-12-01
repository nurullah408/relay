# Relay

#### Chapter 1: src/Relay.Api/Program.cs

1. `CreateBuilder()`: Initialize configuration, logging and hosting
2. `builder.Services`: Register Application dependencies
3. `builder.Build()`: Build the application and configure its HTTP pipeline
4. `app.Run()`: Start the Kestrel Web server
