# Backend Development

Current branch:
feature/backend-foundation

Tech:
- .NET 8
- ASP.NET Core Web API

Architecture:
Controller
↓
Service
↓
Commerce Gateway
↓
Dify / Swiggy MCP

Rules:

- Thin controllers
- Use DI
- Use HttpClientFactory
- Async all the way
- ILogger
- Global exception middleware
- Standard API response
- Never expose secrets
- Read from environment variables