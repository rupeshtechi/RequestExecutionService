using FluentValidation;
using Microsoft.OpenApi.Models;
using RequestExecutionService.Config;
using RequestExecutionService.Executors;
using RequestExecutionService.Logging;
using RequestExecutionService.Metrics;
using RequestExecutionService.Models;
using RequestExecutionService.Resilience;
using RequestExecutionService.Services;
using RequestExecutionService.Validators;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.IO;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Request Execution Service",
        Version = "v1",
        Description = "A proxy service that executes HTTP and PowerShell requests with retry policies"
    });

    // Add support for custom headers
    options.OperationFilter<AddRequiredHeaderParameter>();
});

// Register HttpClient factory
// Register HttpClient factory with SSL configuration
builder.Services.AddHttpClient("DefaultClient")
 .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
 {
     ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator,
     SslProtocols = System.Security.Authentication.SslProtocols.Tls12 | System.Security.Authentication.SslProtocols.Tls13
 });

builder.Services.AddHttpClient(); // Keep default client for backward compatibility

builder.Services.AddHttpClient();

// Register application services as singletons
builder.Services.AddSingleton<IMetricsAggregator, MetricsAggregator>();
builder.Services.AddSingleton<IStructuredLogger, StructuredLogger>();
builder.Services.AddSingleton<IExecutorFactory, ExecutorFactory>();

// Register scoped services
builder.Services.AddScoped<IResiliencePolicy, RetryPolicy>();
builder.Services.AddScoped<IRequestOrchestrator, RequestOrchestrator>();

// Register FluentValidation validators
builder.Services.AddScoped<IValidator<ExecutionRequest>, ExecutionRequestValidator>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();

// Make Program class accessible for integration tests
public partial class Program { }


