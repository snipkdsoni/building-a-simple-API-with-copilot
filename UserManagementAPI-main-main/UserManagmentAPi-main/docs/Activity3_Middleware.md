# Activity 3: Middleware Implementation

## Middleware Overview
Using Microsoft Copilot, we implemented three middleware components to address non-functional requirements:
1. **Error Handling**: Formats unhandled exceptions into standardized JSON API errors.
2. **Authentication**: Rejects requests lacking a valid "Authorization" token with a `401 Unauthorized` status.
3. **Logging**: Logs inbound request parameters and outbound response status codes.

## Pipeline Configuration
Copilot ensured the middlewares were registered in the requested order:
1. `ErrorHandlingMiddleware`
2. `AuthenticationMiddleware`
3. `LoggingMiddleware`
