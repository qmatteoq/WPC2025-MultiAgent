# Agent-to-Agent Client Application

This Python application demonstrates how to use the A2A (Agent-to-Agent) framework to connect multiple agents in a workflow for processing user queries.

## Features

- **A2A Agent Integration**: Connects to a remote agent via the A2A protocol
- **Workflow Management**: Chains agents together using the workflow builder
- **Azure OpenAI Integration**: Uses Azure OpenAI for the summarizer agent
- **Streaming Output**: Real-time streaming of agent responses
- **Environment-based Configuration**: Secure configuration via environment variables

## Prerequisites

- Python 3.8 or higher
- [uv](https://docs.astral.sh/uv/) package manager
- Access to Azure OpenAI service
- Running A2A agent server (default: http://localhost:5210/)

## Installation

1. **Install uv** (if not already installed):
   ```powershell
   powershell -ExecutionPolicy ByPass -c "irm https://astral.sh/uv/install.ps1 | iex"
   ```

2. **Install dependencies**:
   ```powershell
   uv sync
   ```
   
   This will create a `.venv` directory and install all dependencies.

3. **Configure environment variables**:
   - Copy `.env.example` to `.env`
   - Fill in your Azure OpenAI credentials and agent configuration:
     ```
     AZURE_OPENAI_CHAT_DEPLOYMENT_NAME=your-deployment-name
     AZURE_OPENAI_CHAT_ENDPOINT_NAME=https://your-endpoint.openai.azure.com/
     AZURE_OPENAI_CHAT_API_KEY=your-api-key
     AGENT_BASE_URL=http://localhost:5210/
     AGENT_CARD_PATH=/.well-known/agent.json
     ```

## Usage

Run the application using uv:

```powershell
uv run main.py
```

Or activate the virtual environment and run directly:

```powershell
.\.venv\Scripts\Activate.ps1
python main.py
```

The application will:
1. Connect to the A2A agent server
2. Retrieve the agent card
3. Create a workflow with the A2A agent and summarizer agent
4. Process the query "Give me an overview about Copilot Studio"
5. Display streaming results and final output

## Project Structure

```
Agent2Agent.Client/
├── main.py              # Main application entry point
├── requirements.txt     # Python dependencies
├── .env.example        # Example environment configuration
├── .env                # Your local environment configuration (not in git)
├── a2a.ipynb           # Original Jupyter notebook (reference)
└── README.md           # This file
```

## Architecture

The application uses a workflow pattern:

```
User Query → A2A Agent → Summarizer Agent → Final Output
```

1. **A2A Agent**: Fetches information about the requested topic
2. **Summarizer Agent**: Processes the information and creates a summary with key points

## Customization

### Changing the Query

Edit the `query` variable in the `main()` function:

```python
query = "Your custom query here"
```

### Modifying Agent Behavior

Update the summarizer agent instructions in the `setup_agents()` method:

```python
summarizer_agent = AzureOpenAIChatClient(...).create_agent(
    instructions="Your custom instructions here",
    name="Summarizer"
)
```

### Adding More Agents

Extend the workflow in the `run_workflow()` method:

```python
workflow = (
    WorkflowBuilder()
    .set_start_executor(a2a_agent)
    .add_edge(a2a_agent, summarizer_agent)
    .add_edge(summarizer_agent, your_new_agent)  # Add more agents
    .build()
)
```

## Error Handling

The application includes error handling for:
- Missing environment variables
- Network connectivity issues
- Agent execution errors

Errors are logged to the console with detailed stack traces for debugging.

## Development

For development, you may want to:

1. Add logging:
   ```python
   import logging
   logging.basicConfig(level=logging.DEBUG)
   ```

2. Use a different timeout for HTTP requests:
   ```python
   async with httpx.AsyncClient(timeout=120.0) as http_client:
   ```

3. Add interactive query input:
   ```python
   query = input("Enter your query: ")
   ```

## License

See the main project LICENSE file.
