# WPC 2025 Milan - Multi-Agent Scenarios in the Microsoft 365 Ecosystem

Welcome to the **WPC 2025 Multi-Agent Demo Repository**! This collection showcases various multi-agent architectures and patterns within the Microsoft 365 ecosystem, demonstrating how AI agents can collaborate, orchestrate workflows, and provide intelligent assistance across different scenarios.

## 🎯 Overview

This repository contains multiple projects demonstrating different approaches to building and orchestrating multi-agent systems using Microsoft technologies. Each project highlights specific patterns and capabilities:

- **Agent-to-Agent Communication** (A2A protocol)
- **Multi-Agent Orchestration** with Microsoft 365 Agents SDK
- **Declarative Agents** for Microsoft 365 Copilot
- **Copilot Studio Integration** for enterprise conversational AI

## 📁 Repository Structure

### 🔗 A2A - Agent-to-Agent Communication

**Location:** `A2A/`

Demonstrates the **Agent-to-Agent (A2A) framework** for connecting multiple agents in a distributed architecture. This solution showcases how agents can discover, communicate, and collaborate using a standardized protocol.

**Key Components:**
- **Agent2Agent.Server** (.NET): A2A-enabled server exposing a Learn Agent that provides Microsoft documentation assistance using MCP (Model Context Protocol)
- **Agent2Agent.Client** (Python): Client application demonstrating workflow orchestration by chaining the A2A agent with a summarizer agent
- **MFA-Copilot.AppHost**: .NET Aspire host for managing the multi-agent application lifecycle

**Key Features:**
- Agent discovery via agent cards (`.well-known/agent.json`)
- Standardized A2A protocol communication
- Workflow-based agent orchestration
- Integration with Azure OpenAI
- Real-time streaming responses

---

### 🤖 M365-MultiAgent - Microsoft 365 Multi-Agent Application

**Location:** `M365-MultiAgent/`

A complete multi-agent application built with the **Microsoft 365 Agents SDK** and **Semantic Kernel**, demonstrating how to create conversational AI agents that can be deployed in Microsoft Teams and tested in the Microsoft 365 Agents Playground.

**Key Components:**
- **M365Agent**: Microsoft 365 Agents Toolkit project with app manifest and deployment configuration
- **M365MultiAgent**: ASP.NET Core bot application implementing the Weather Agent

**Key Features:**
- Integration with Microsoft Teams
- Support for Microsoft 365 Agents Playground
- Azure OpenAI-powered conversational capabilities
- Dev tunnel support for local development
- Production-ready authentication and state management

---

### 📋 Multi-DA - Multiple Declarative Agents

**Location:** `Multi-DA/`

Showcases multiple **Declarative Agents** for Microsoft 365 Copilot, each specialized for different organizational functions. This demonstrates how declarative agents can be used to create purpose-built Copilot experiences without custom code.

**Projects:**
- **DA-HRAgent**: HR-focused declarative agent for employee assistance
- **DA-ITAgent**: IT support declarative agent for technical queries
- **DA-Triage**: Triage agent for routing and prioritizing requests

**Key Features:**
- No-code/low-code agent creation
- Customized instructions and behavior per agent
- Grounding with organizational knowledge
- Conversation starters for user guidance
- Integration with Microsoft 365 Copilot

---

### 💬 MultiAgent.CopilotStudio - Copilot Studio Integration

**Location:** `MultiAgent.CopilotStudio/`

Demonstrates integration with **Microsoft Copilot Studio** (formerly Power Virtual Agents) for building enterprise conversational AI experiences that can be orchestrated with other AI agents.

**Key Components:**
- Connection to Copilot Studio agents via Direct Line API
- Authentication with Microsoft Entra ID
- Support for both streaming and non-streaming responses
- Configuration-driven agent discovery

**Key Features:**
- Enterprise-grade conversational AI
- Integration with Power Platform ecosystem
- Multi-cloud support (Prod, GCC, DoD, etc.)
- Published and draft agent testing
- Workflow orchestration capabilities

---

## 🛠 Technologies Used

- **Microsoft 365 Agents SDK** - Framework for building conversational AI agents
- **Semantic Kernel** - AI orchestration SDK
- **A2A Framework** - Agent-to-Agent communication protocol
- **Azure OpenAI** - Large language model capabilities
- **Microsoft Copilot Studio** - Enterprise conversational AI platform
- **Microsoft Teams** - Deployment platform for agents
- **.NET 8.0** - Backend runtime
- **Python** - Client applications and notebooks
- **.NET Aspire** - Cloud-native orchestration
- **Microsoft 365 Agents Toolkit** - Development and deployment tooling

## 🎓 Learning Objectives

By exploring these projects, you'll understand:

1. **Agent Communication Patterns**: How agents discover and communicate using standardized protocols
2. **Workflow Orchestration**: Chaining multiple agents to accomplish complex tasks
3. **Declarative vs. Code-First Approaches**: When to use declarative agents vs. custom-coded solutions
4. **Enterprise Integration**: Connecting agents with Microsoft 365, Copilot Studio, and Azure services
5. **Multi-Agent Architectures**: Different patterns for organizing and coordinating multiple AI agents
6. **Deployment Strategies**: Local development, testing, and production deployment options

## 🚀 Getting Started

Each project folder contains its own README with specific setup instructions. Generally, you'll need:

- **Visual Studio 2022** or **Visual Studio Code** with Microsoft 365 Agents Toolkit extension
- **.NET 8.0 SDK**
- **Python 3.8+** (for Python projects)
- **Azure OpenAI** or **OpenAI API** access
- **Microsoft 365** developer account (for Teams deployment)
- **Microsoft 365 Copilot license** (for declarative agents)

## 📚 Additional Resources

- [Microsoft 365 Agents SDK Documentation](https://github.com/microsoft/Agents)
- [Microsoft 365 Agents Toolkit](https://docs.microsoft.com/microsoftteams/platform/toolkit/teams-toolkit-fundamentals)
- [Semantic Kernel](https://learn.microsoft.com/semantic-kernel/)
- [Declarative Agents for Microsoft 365](https://learn.microsoft.com/microsoft-365-copilot/extensibility/build-declarative-agents)
- [Microsoft Copilot Studio](https://learn.microsoft.com/microsoft-copilot-studio/)
- [A2A Framework Documentation](https://github.com/microsoft/agents-a2a)

## 📄 License

See [LICENSE](LICENSE) file for details.

## 🤝 Contributing

See [CODE_OF_CONDUCT.md](CODE_OF_CONDUCT.md) and [SUPPORT.md](SUPPORT.md) for contribution guidelines and support information.

## 🔒 Security

Please report security vulnerabilities following the guidelines in [SECURITY.md](SECURITY.md).

---

**WPC 2025 Milan** - Building the Future of Multi-Agent AI in Microsoft 365
