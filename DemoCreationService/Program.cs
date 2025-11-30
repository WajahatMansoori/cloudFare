using DemoCreationApplication.Interfaces;
using DemoCreationApplication.Service;
using DemoCreationService;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<Worker>();

builder.Services.AddScoped<ICloudFlareIntegrationService, CloudFareIntegrationService>();
//builder.Services.AddHttpClient(); //

//builder.Services.AddHttpContextAccessor();

// Register the worker service
builder.Services.AddHostedService<DemoCreationWorker>();

var host = builder.Build();
host.Run();
