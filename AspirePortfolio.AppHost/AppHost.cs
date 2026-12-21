var builder = DistributedApplication.CreateBuilder(args);

// Add connection strings when running locally, stored in secrets.json
//var db = builder.AddConnectionString("DbConnection");

var server = builder.AddDotnetProject("server", "../AspirePortfolio.Server/AspirePortfolio.Server.csproj")
    .WithHttpHealthCheck("/health")
    .WithExternalHttpEndpoints();
    //.WithReference(db);

var webfrontend = builder.AddViteApp("webfrontend", "../frontend")
    .WithReference(server)
    .WaitFor(server);

server.PublishWithContainerFiles(webfrontend, "wwwroot");

builder.Build().Run();
