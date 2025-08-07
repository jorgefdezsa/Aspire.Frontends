using Aspire.Hosting;

var builder = DistributedApplication.CreateBuilder(args);

var apiService = builder.AddProject<Projects.AspireAppDemo_ApiService>("apiservice");

builder.AddViteApp(name: "frontend-react", workingDirectory: "../src/frontend-react")
    .WithReference(apiService)
    .WaitFor(apiService)
    .WithNpmPackageInstallation();

builder.AddViteApp(name: "frontend-angular", workingDirectory: "../src/frontend-angular")
    .WithReference(apiService)
    .WaitFor(apiService)
    .WithNpmPackageInstallation();

builder.AddViteApp(name: "frontend-vue", workingDirectory: "../src/frontend-vue")
    .WithReference(apiService)
    .WaitFor(apiService)
    .WithNpmPackageInstallation();

builder.AddViteApp(name: "frontend-vanilla", workingDirectory: "../src/frontend-vanilla")
    .WithReference(apiService)
    .WaitFor(apiService)
    .WithNpmPackageInstallation();

builder.Build().Run();
