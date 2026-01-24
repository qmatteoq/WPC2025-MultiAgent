using Azure.AI.Agents.Persistent;
using Azure.AI.Projects;
using Azure.AI.Projects.OpenAI;
using Azure.Identity;
using Microsoft.Agents.AI;

namespace M365MultiAgent.Bot.Agents
{
    public class EnterpriseKnowledgeAgent
    {
        private readonly string agentName;
        private readonly string foundryEndpoint;

        public EnterpriseKnowledgeAgent(IConfiguration configuration)
        {
            foundryEndpoint = configuration["Azure:FoundryEndpoint"] ?? throw new ArgumentNullException("FoundryEndpoint configuration is missing");
            agentName = configuration["Azure:FoundryAgentName"] ?? throw new ArgumentNullException("FoundryAgentName configuration is missing");
        }

        public async Task<AIAgent> InitializeAgent()
        {
            AIProjectClient projectClient = new(endpoint: new Uri(foundryEndpoint), tokenProvider: new DefaultAzureCredential());
            AgentRecord agentRecord = projectClient.Agents.GetAgent(agentName);

            var agent = projectClient.AsAIAgent(agentRecord);

            return agent;
        }
    }
}
