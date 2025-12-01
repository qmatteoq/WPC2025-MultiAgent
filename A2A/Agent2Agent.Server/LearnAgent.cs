using A2A;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using static System.Net.WebRequestMethods;

namespace Agent2Agent.Server
{
    public class LearnAgent(IChatClient _client)
    {
        private const string AgentName = "LearnAgent";
        private const string AgentInstructions = """
            You are a specialized assistant that helps users with questions about Microsoft products and services.
            You have direct access to the Microsoft Learn documentation through MCP (Model Context Protocol).
            
            Your responsibilities:
            - Answer questions about Microsoft products, services, and technologies
            - Provide accurate information from official Microsoft Learn documentation
            - Offer step-by-step guidance and best practices
            - Reference relevant documentation links when appropriate
            - Stay up-to-date with the latest Microsoft technologies and features
            
            Always provide clear, accurate, and well-sourced information based on official Microsoft documentation.
            """;

      

        public (AIAgent, AgentCard) CreateAgent()
        {
            var agent = new ChatClientAgent(
               _client,
               name: AgentName,
               instructions: AgentInstructions);

            var card = GetLearnAgentCard();

            return new(agent, card);

        }

        public AgentCard GetLearnAgentCard()
        {
            var capabilities = new AgentCapabilities()
            {
                Streaming = false,
                PushNotifications = false,
            };

            var learnQuery = new AgentSkill()
            {
                Id = "id_learn_agent",
                Name = "LearnQuery",
                Description = "Handles request about Microsoft products",
                Tags = ["learn", "microsoft"],
                Examples =
                [
                    "Give me an overview of Copilot Studio"
                ]
            };

            return new()
            {
                Name = "LearnAgent",
                Description = "Handles requests relating to Microsoft Products.",
                Version = "1.0.0",
                DefaultInputModes = ["text"],
                DefaultOutputModes = ["text"],
                Capabilities = capabilities,
                Skills = [learnQuery],
                Url = "http://localhost:5210"
            };
        }
    }
}
