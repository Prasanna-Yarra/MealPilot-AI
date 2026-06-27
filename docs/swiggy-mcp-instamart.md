# Swiggy MCP Instamart Integration Notes

## Current status

The backend has an Instamart-only Swiggy MCP foundation. It is ready for staging credentials, but it has not been tested against real Swiggy MCP traffic because credentials have not been received yet.

Angular is not integrated with these endpoints yet. These endpoints are backend test endpoints only.

Do not merge this branch into `main` until real Swiggy MCP staging credentials are configured and the endpoints are tested against Swiggy MCP.

## Implemented tools

- `get_addresses`
- `search_products`

The current implementation keeps Swiggy MCP response payloads raw as `JsonElement` because real response schemas have not been validated with staging credentials.

## Not implemented yet

- OAuth PKCE flow
- Token refresh
- `update_cart`
- `get_cart`
- `checkout`
- `track_order`
- Swiggy Food MCP
- Swiggy Dineout MCP
- Angular UI integration

## Required configuration

Configuration section:

```json
{
  "SwiggyMcp": {
    "BaseUrl": "https://mcp.swiggy.com",
    "InstamartEndpoint": "/im",
    "ClientId": "",
    "ClientSecret": "",
    "RedirectUri": "",
    "AccessToken": ""
  }
}
```

Required staging secrets:

- `SwiggyMcp__ClientId`
- `SwiggyMcp__ClientSecret`
- `SwiggyMcp__RedirectUri`
- `SwiggyMcp__AccessToken`

Use user-secrets or environment variables. Do not commit access tokens or client secrets.

Current placeholder auth reads `SwiggyMcp__AccessToken`. OAuth PKCE and token refresh are intentionally deferred until staging credentials arrive.

## Test endpoints

### Get addresses

```http
GET /api/v1/instamart/addresses
```

Requires Swiggy MCP staging credentials.

### Search products

```http
POST /api/v1/instamart/search-products
Content-Type: application/json

{
  "addressId": "ADDRESS_ID_FROM_GET_ADDRESSES",
  "query": "paneer"
}
```

Requires Swiggy MCP staging credentials.

## Testing steps after credentials arrive

1. Configure Swiggy MCP secrets using user-secrets or environment variables.
2. Start the .NET API locally.
3. Open Swagger and confirm both Instamart endpoints mention staging credentials.
4. Call `GET /api/v1/instamart/addresses`.
5. Copy a valid `addressId` from the raw response.
6. Call `POST /api/v1/instamart/search-products` with that `addressId` and a simple query such as `paneer`.
7. Verify no tokens, client secrets, prices, availability, ratings, ETAs, offers, images, or listing names are modified by the backend.
8. Save real response samples outside source control if needed for schema analysis.

## Proposed test project structure

No backend test project exists yet. A small future test project could be added as:

```text
MealPilot.Api/tests/MealPilot.Api.Tests/
  Services/
    Commerce/
      InstamartServiceTests.cs
    Swiggy/
      SwiggyAuthServiceTests.cs
      SwiggyMcpClientTests.cs
  Controllers/
    InstamartControllerTests.cs
```

Recommended test stack:

- xUnit
- FluentAssertions
- Moq or NSubstitute
- ASP.NET Core `WebApplicationFactory` only if endpoint-level integration tests are needed

Initial unit tests should mock `ISwiggyMcpClient` for `InstamartService` and mock `ISwiggyAuthService` for `SwiggyMcpClient`.
