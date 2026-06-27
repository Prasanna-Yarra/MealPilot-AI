# MealPilot Copilot Instructions

MealPilot is an AI-powered food decision intelligence platform.

## Tech Stack

- Angular frontend
- .NET 8 Web API backend
- Dify AI workflow
- Future Swiggy MCP integration for Food, Instamart, and Dineout

## Architecture

Angular UI
→ .NET Web API Proxy
→ Dify AI workflow
→ Swiggy MCP services
→ Angular UI response rendering

## Core Rules

- Never expose Dify API keys in Angular.
- Never expose Swiggy MCP credentials in Angular.
- Angular must call only the .NET backend.
- .NET backend handles Dify, Swiggy MCP, auth, logging, retries, and configuration.
- Keep controllers thin.
- Put business logic in services.
- Use dependency injection.
- Use `IHttpClientFactory`.
- Use strongly typed DTOs.
- Use `ILogger`.
- Do not rewrite working code unnecessarily.

## Swiggy MCP Rules

Before writing Swiggy MCP code, check official docs:

- https://mcp.swiggy.com/builders/llms.txt
- https://mcp.swiggy.com/builders/llms-full.txt
- https://mcp.swiggy.com/builders/docs/

Rules:

- Never invent MCP tool names.
- Never invent parameters.
- Never invent response schemas.
- Do not scrape Swiggy data.
- Do not cache Swiggy listing data unless explicitly allowed.
- Do not modify Swiggy prices, availability, ratings, ETAs, offers, images, or listing names.
- Display Swiggy content as returned.
- Add “Powered by Swiggy” wherever MCP data is shown.

## .NET Backend Guidelines

- Use .NET 8.
- Prefer clean folder structure:
  - Controllers
  - Services
  - Services/Interfaces
  - Services/Dify
  - Services/Commerce
  - DTOs
  - Models
  - Configuration
  - Middleware
  - Extensions
  - Common
- Use async/await.
- Avoid business logic in controllers.
- Return consistent API responses.
- Add safe logging, but never log secrets.
- Read secrets from config/environment variables.

## Angular Guidelines

- Use standalone components.
- Use TailwindCSS.
- Keep UI responsive.
- Angular should not parse or store secret keys.
- Angular should call backend endpoint only.
- Preserve existing UI behavior unless explicitly asked.

## Current Backend Goal

We are on branch:

`feature/backend-foundation`

Goal:

- Improve backend foundation.
- Add exception middleware.
- Add response wrapper.
- Add health endpoint.
- Prepare Commerce Gateway placeholders.
- Do not implement Swiggy MCP yet.

## Future MCP Plan

Integration order:

1. Instamart MCP
2. Swiggy Food MCP
3. Dineout MCP

MCP placement:

- Instamart MCP goes after Grocery Optimization / Ingredient Availability.
- Food MCP is used when final decision is Order Food.
- Dineout MCP is used when final decision is Dineout.