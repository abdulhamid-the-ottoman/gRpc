// BrokenTelephone/BrokenTelephone.Api/Program.cs
using BrokenTelephone.Api.Services;
using BrokenTelephone.Application;
using BrokenTelephone.Domain;
using BrokenTelephone.Infrastructure;

using Grpc.AspNetCore.Server;
using Microsoft.AspNetCore.Server.Kestrel.Core;


//Open Telemetry

using OpenTelemetry;
using OpenTelemetry.Trace;                 // TracerProviderBuilder
using OpenTelemetry.Resources;             // ResourceBuilder
using OpenTelemetry.Exporter;              // OtlpExportProtocol
using OpenTelemetry.Instrumentation.GrpcNetClient; // AddGrpcClientInstrumentation



// Program.cs (very early)
AppContext.SetSwitch("System.Net.Http.SocketsHttpHandler.Http2UnencryptedSupport", true);

var builder = WebApplication.CreateBuilder(args);

// Set up OpenTelemetry tracing
builder.Services.AddOpenTelemetry()
    .ConfigureResource(rb =>
        rb.AddService(builder.Configuration["OTEL_SERVICE_NAME"] ?? "brokentelephone-csharp"))
    .WithTracing(tp => tp
        .AddAspNetCoreInstrumentation()
        .AddGrpcClientInstrumentation()
        .AddOtlpExporter(o =>
        {
            o.Endpoint = new Uri(builder.Configuration["OTEL_EXPORTER_OTLP_ENDPOINT"] ?? "http://opentelemetry-collector:4317");
            o.Protocol = OtlpExportProtocol.Grpc;
        }));

// Add services to the container.
builder.Services.AddGrpc();
builder.Services.AddGrpcReflection();

// --- Dependency Injection wiring for Onion Architecture ---
// Infrastructure Layer
builder.Services.AddSingleton<IPlayerClient, PlayerClient>();

// Application Layer
builder.Services.AddScoped<PlayerService>();
// --- End wiring ---


builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenAnyIP(5002, o => o.Protocols = HttpProtocols.Http2); // HTTP/2
});


var app = builder.Build();

// Configure the HTTP request pipeline.
app.MapGrpcService<GrpcPlayerService>();
// Enable reflection (you can guard it to dev if you want)
app.MapGrpcReflectionService();
app.MapGet("/", () => "Communication with gRPC endpoints must be made through a gRPC client.");

app.Run();