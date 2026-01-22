using A2A;
using A2A.AspNetCore;
using Agent2Agent.Server;
using Azure.AI.OpenAI;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Add CORS services
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var endpoint = builder.Configuration["Azure:OpenAIEndpoint"];
var apiKey = builder.Configuration["Azure:OpenAIApiKey"];
var deploymentName = builder.Configuration["Azure:OpenAIDeploymentName"];

var client = new AzureOpenAIClient(
    endpoint: new Uri(endpoint),
    credential: new System.ClientModel.ApiKeyCredential(apiKey))
    .GetChatClient(deploymentName)
    .AsIChatClient()
    .AsBuilder()
    .UseFunctionInvocation()
    .Build();

builder.Services.AddChatClient(client);

var app = builder.Build();

app.MapDefaultEndpoints();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

//app.UseHttpsRedirection();

// Enable CORS middleware
app.UseCors();

LearnAgent learnAgent = new LearnAgent(client);
var hostAgent = learnAgent.CreateAgent();

//Map custom agent card endpoint that constructs URL dynamically from the request
app.MapGet("/.well-known/agent.json", (HttpContext context) => 
{
    var request = context.Request;
    
    // Check for forwarded headers (used by dev tunnels and proxies)
    var forwardedHost = request.Headers["X-Forwarded-Host"].FirstOrDefault();
    var forwardedProto = request.Headers["X-Forwarded-Proto"].FirstOrDefault();
    
    var scheme = forwardedProto ?? request.Scheme;
    var host = forwardedHost ?? request.Host.ToString();
    
    var baseUrl = $"{scheme}://{host}";
    var hostCard = learnAgent.GetLearnAgentCard(baseUrl);
    return Results.Json(hostCard);
})
    .WithName("AgentCard")
    .Produces<AgentCard>(200);

var a2aTaskManager = app.MapA2A(hostAgent, path: "/", agentCard: null, taskManager => app.MapWellKnownAgentCard(taskManager, "/"));


app.Run();
