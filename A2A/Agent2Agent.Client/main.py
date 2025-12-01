"""
Agent-to-Agent Client Application

This application demonstrates how to use the A2A (Agent-to-Agent) framework
to connect multiple agents in a workflow for processing user queries.
"""

import asyncio
import os
from typing import Optional

import httpx
from a2a.client import A2ACardResolver
from agent_framework.a2a import A2AAgent
from agent_framework import (
    WorkflowBuilder,
    AgentRunUpdateEvent,
    WorkflowOutputEvent,
)
from agent_framework.azure import AzureOpenAIChatClient
from dotenv import load_dotenv


class A2AClientApplication:
    """Main application class for Agent-to-Agent client."""

    def __init__(self):
        """Initialize the application and load environment variables."""
        load_dotenv()
        
        self.deployment_name = os.getenv('AZURE_OPENAI_CHAT_DEPLOYMENT_NAME')
        self.endpoint_name = os.getenv('AZURE_OPENAI_CHAT_ENDPOINT_NAME')
        self.api_key = os.getenv('AZURE_OPENAI_CHAT_API_KEY')
        self.agent_base_url = os.getenv('AGENT_BASE_URL', 'http://localhost:5210/')
        self.agent_card_path = os.getenv('AGENT_CARD_PATH', '/.well-known/agent.json')
        
        self._validate_configuration()

    def _validate_configuration(self) -> None:
        """Validate that all required environment variables are set."""
        required_vars = {
            'AZURE_OPENAI_CHAT_DEPLOYMENT_NAME': self.deployment_name,
            'AZURE_OPENAI_CHAT_ENDPOINT_NAME': self.endpoint_name,
            'AZURE_OPENAI_CHAT_API_KEY': self.api_key,
        }
        
        missing_vars = [key for key, value in required_vars.items() if not value]
        if missing_vars:
            raise ValueError(
                f"Missing required environment variables: {', '.join(missing_vars)}"
            )

    async def setup_agents(self, http_client: httpx.AsyncClient) -> tuple:
        """
        Set up the A2A agent and summarizer agent.
        
        Args:
            http_client: Async HTTP client for making requests
            
        Returns:
            Tuple of (a2a_agent, summarizer_agent)
        """
        # Initialize the A2A card resolver
        resolver = A2ACardResolver(
            httpx_client=http_client,
            base_url=self.agent_base_url
        )

        # Get agent card from the well-known location
        agent_card = await resolver.get_agent_card(
            relative_card_path=self.agent_card_path
        )

        # Create A2A agent instance
        a2a_agent = A2AAgent(
            name=agent_card.name,
            description=agent_card.description,
            agent_card=agent_card,
            url=self.agent_base_url
        )

        # Create the summarizer agent using Azure OpenAI
        summarizer_agent = AzureOpenAIChatClient(
            deployment_name=self.deployment_name,
            endpoint=self.endpoint_name,
            api_key=self.api_key
        ).create_agent(
            instructions=(
                "You are a summarizer agent. You will receive a report about a "
                "Microsoft product, your goal is to summarize it and to create a "
                "table with the key items."
            ),
            name="Summarizer"
        )

        return a2a_agent, summarizer_agent

    async def run_workflow(self, query: str) -> None:
        """
        Execute the agent workflow with the given query.
        
        Args:
            query: The user query to process through the agent workflow
        """
        async with httpx.AsyncClient(timeout=60.0) as http_client:
            # Set up agents
            a2a_agent, summarizer_agent = await self.setup_agents(http_client)

            # Build the workflow
            workflow = (
                WorkflowBuilder()
                .set_start_executor(a2a_agent)
                .add_edge(a2a_agent, summarizer_agent)
                .build()
            )

            # Run the workflow and stream events
            last_executor_id: Optional[str] = None

            print(f"Processing query: {query}\n")
            print("=" * 80)
            print("Waiting for response...\n")

            result = await workflow.run(query)
            
            print("=" * 80)
            print("FINAL OUTPUT")
            print("=" * 80)
            print(result)


async def main():
    """Main entry point for the application."""
    try:
        load_dotenv()

        app = A2AClientApplication()
        
        # Default query - can be modified or made interactive
        query = "Give me an overview about Copilot Studio"
        
        await app.run_workflow(query)
        
    except ValueError as e:
        print(f"Configuration Error: {e}")
        print("\nPlease ensure all required environment variables are set in your .env file.")
        return 1
    except Exception as e:
        print(f"Error: {e}")
        import traceback
        traceback.print_exc()
        return 1
    
    return 0


if __name__ == "__main__":
    exit_code = asyncio.run(main())
    exit(exit_code if exit_code else 0)
