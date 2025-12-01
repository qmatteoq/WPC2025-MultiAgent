using Aspire.Hosting;

var builder = DistributedApplication.CreateBuilder(args);

var server = builder.AddProject<Projects.Agent2Agent_Server>("agent2agent-server");

builder.AddPythonApp("agent2agent-client", "../Agent2Agent.Client", "main.py")
    .WithUv()
    .WithReference(server);

builder.Build().Run();
