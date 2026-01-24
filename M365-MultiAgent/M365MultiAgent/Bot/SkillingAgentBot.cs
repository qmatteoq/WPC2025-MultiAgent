using Azure.AI.OpenAI;
using M365MultiAgent.Bot.Agents;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Agents.Builder;
using Microsoft.Agents.Builder.App;
using Microsoft.Agents.Builder.State;
using Microsoft.Agents.Core.Models;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection.Extensions;


namespace M365MultiAgent.Bot;

public class SkillingAgentBot : AgentApplication
{
    private readonly IConfiguration configuration;
    public SkillingAgentBot(AgentApplicationOptions options, IConfiguration configuration) : base(options)
    {
        OnConversationUpdate(ConversationUpdateEvents.MembersAdded, WelcomeMessageAsync);
        OnActivity(ActivityTypes.Message, MessageActivityAsync, rank: RouteRank.Last);
        this.configuration = configuration;
    }

    protected async Task MessageActivityAsync(ITurnContext turnContext, ITurnState turnState, CancellationToken cancellationToken)
    {
        // Setup local service connection
        ServiceCollection serviceCollection = [
            new ServiceDescriptor(typeof(ITurnState), turnState),
            new ServiceDescriptor(typeof(ITurnContext), turnContext)
        ];

        var client = new AzureOpenAIClient(
            endpoint: new Uri(configuration["Azure:OpenAIEndpoint"]),
            credential: new System.ClientModel.ApiKeyCredential(configuration["Azure:OpenAIApiKey"]))
            .GetChatClient(configuration["Azure:OpenAIDeploymentName"])
            .AsIChatClient();

        var learnAgent = await (new LearnAgent(client)).InitializeAgent();
        var enterpriseAgent = await (new EnterpriseKnowledgeAgent(configuration)).InitializeAgent();
        var reportAgent = await (new ReportAgent(client)).InitializeAgent();

        var prompt = turnContext.Activity.Text;

        var workflow = AgentWorkflowBuilder.BuildSequential(learnAgent, enterpriseAgent, reportAgent);
        var workflowAgent = workflow.AsAgent();
        var thread = await workflowAgent.GetNewThreadAsync();

        await turnContext.StreamingResponse.QueueInformativeUpdateAsync("Working on a response for you");

        await foreach (var response in workflowAgent.RunStreamingAsync(prompt))
        {
            turnContext.StreamingResponse.QueueTextChunk(response.Text);
        }

        await turnContext.StreamingResponse.EndStreamAsync(cancellationToken);

        // End the streaming response
    }

    protected async Task WelcomeMessageAsync(ITurnContext turnContext, ITurnState turnState, CancellationToken cancellationToken)
    {
        foreach (ChannelAccount member in turnContext.Activity.MembersAdded)
        {
            if (member.Id != turnContext.Activity.Recipient.Id)
            {
                await turnContext.SendActivityAsync(MessageFactory.Text("Hello and Welcome! I'm here to help with all your skilling needs!"), cancellationToken);
            }
        }
    }
}