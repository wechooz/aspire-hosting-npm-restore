var builder = DistributedApplication.CreateBuilder(args);

builder.AddDotnetProject("webapplication", "../WebApplication/WebApplication.csproj")
    .AddNpmRestore();

await builder.Build().RunAsync();
