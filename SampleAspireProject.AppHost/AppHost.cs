var builder = DistributedApplication.CreateBuilder(args);

Environment.SetEnvironmentVariable("ASPIRE_ALLOW_UNSECURED_TRANSPORT", "true");

var apiService = builder.AddProject<Projects.SampleAspireProject_ApiService>("apiservice")
    .WithHttpHealthCheck("/health");

builder.AddProject<Projects.SampleAspireProject_Web>("webfrontend")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health")
    .WithReference(apiService)
    .WaitFor(apiService);

builder.Build().Run();
