// Copyright (c) Microsoft. All rights reserved.

// This sample demonstrates basic usage of CopilotStudioAgent with configuration
// from appsettings.json file, showing both non-streaming and streaming responses.

using Azure.AI.OpenAI;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.CopilotStudio;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Agents.CopilotStudio.Client;
using Microsoft.Agents.CopilotStudio.Client.Discovery;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Identity.Client;
using System;
using System.ComponentModel;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;


// Load configuration from appsettings.json
var environment = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") ?? "Development";
IConfiguration configuration = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.{environment}.json", optional: true, reloadOnChange: true)
    .Build();

// Read configuration values
string environmentId = configuration["CopilotStudio:EnvironmentId"] ?? throw new InvalidOperationException("CopilotStudio:EnvironmentId is not configured in appsettings.json.");
string schemaName = configuration["CopilotStudio:SchemaName"] ?? throw new InvalidOperationException("CopilotStudio:SchemaName is not configured in appsettings.json.");
string appClientId = configuration["CopilotStudio:AppClientId"] ?? throw new InvalidOperationException("CopilotStudio:AppClientId is not configured in appsettings.json.");
string tenantId = configuration["CopilotStudio:TenantId"] ?? throw new InvalidOperationException("CopilotStudio:TenantId is not configured in appsettings.json.");
string? directConnectUrl = configuration["CopilotStudio:DirectConnectUrl"];

// Create connection settings
ConnectionSettings settings = new()
{
    EnvironmentId = environmentId,
    SchemaName = schemaName,
    DirectConnectUrl = directConnectUrl,
    Cloud = PowerPlatformCloud.Prod,
    CopilotAgentType = AgentType.Published
};

// Acquire authentication token
string token = await AcquireTokenAsync(appClientId, tenantId, settings);

// Create HttpClientFactory with authentication handler
ServiceCollection services = new();
services.AddHttpClient("CopilotStudioClient")
    .ConfigurePrimaryHttpMessageHandler(() => new AuthenticatedHttpClientHandler(token));

IHttpClientFactory httpClientFactory = services.BuildServiceProvider().GetRequiredService<IHttpClientFactory>();

// Create CopilotClient
CopilotClient client = new(settings, httpClientFactory, NullLogger.Instance, "CopilotStudioClient");

// Create CopilotStudioAgent
CopilotStudioAgent agent = new(client);

var endpoint = configuration["Azure:OpenAIEndpoint"];
var apiKey = configuration["Azure:OpenAIApiKey"];
var deploymentName = configuration["Azure:OpenAIDeploymentName"];

var azureOpenAiClient = new AzureOpenAIClient(
    endpoint: new Uri(endpoint),
    credential: new System.ClientModel.ApiKeyCredential(apiKey))
    .GetChatClient(deploymentName)
    .AsIChatClient();

string agentName = "TicketAgent";
string instructions = @"You are a helpful assistant that can create tickets into a support system using the create_ticket tool.
            You will receive in input a Markdown table with a list of tasks extracted from a meeting. You must read the entire table 
            and you must create a ticket for each of them. 
            You must provide each ticket to the create_ticket tool using the following JSON format:

            {
                title: string - A short title for the ticket
                description: string - A detailed description of the ticket
                assignedTo: string - The name of the person the ticket is assigned to
            }

            Don't ask for any confirmation, just create the tickets from the action items.";

[Description("Return the price of the given stock")]
string CreateTicket(string title, string description, string assignedTo)
{
    string ticket = $"{title} - {description} - {assignedTo}";
    Console.WriteLine(ticket);
    return ticket;
};


var ticketAgent = new ChatClientAgent(
    azureOpenAiClient,
    name: agentName,
    instructions: instructions,
    tools: [AIFunctionFactory.Create(CreateTicket, name: "create_ticket")]);



var workflow = AgentWorkflowBuilder.BuildSequential(agent, ticketAgent);

var workflowAgent =  workflow.AsAgent("report-agent", "Report agent");
var thread = workflowAgent.GetNewThread();



    // Streaming example
    Console.WriteLine("=== Streaming Response Example ===");
var query = @"
Please analyze the following transcript:

Alice: Thanks for joining. First, we need to finalize the timeline for the new website launch.
Bob: Agreed. I’ll draft the timeline and share it by Wednesday. (Action Item: Bob to draft and share timeline by Wednesday)
Carol: Great. I’ll prepare the initial design mockups by Friday. (Action Item: Carol to prepare design mockups by Friday)
Alice: Perfect. Also, someone needs to schedule a follow-up meeting for next Monday. (Task: Schedule follow-up meeting for next Monday)
Bob: I’ll take that. (Action Item: Bob to schedule follow-up meeting)
Carol: One more thing: we should review the vendor contract before the end of the week. (Task: Review vendor contract before Friday)
Alice: Good point. Let’s make sure that’s done.";

await foreach (var update in workflowAgent.RunStreamingAsync(query, thread))
{ 
    Console.Write(update);
}


// Token acquisition helper method
static async Task<string> AcquireTokenAsync(string clientId, string tenantId, ConnectionSettings settings)
{
    IPublicClientApplication app = PublicClientApplicationBuilder.Create(clientId)
        .WithAuthority(AadAuthorityAudience.AzureAdMyOrg)
        .WithTenantId(tenantId)
        .WithRedirectUri("http://localhost") // Required for interactive authentication
        .Build();

    string[] scopes = [CopilotClient.ScopeFromSettings(settings)];

    AuthenticationResult authResult = await app.AcquireTokenInteractive(scopes)
        .WithPrompt(Microsoft.Identity.Client.Prompt.SelectAccount)
        .ExecuteAsync();

    return authResult.AccessToken;
}

// Custom HTTP handler that adds authentication header to all requests
sealed class AuthenticatedHttpClientHandler : HttpClientHandler
{
    private readonly string _token;

    public AuthenticatedHttpClientHandler(string token)
    {
        this._token = token;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", this._token);
        return await base.SendAsync(request, cancellationToken);
    }
}
