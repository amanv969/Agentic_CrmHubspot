# Agentic CRM HubSpot

Agentic CRM HubSpot is an ASP.NET Core 9 web application that combines a
HubSpot CRM integration with Microsoft Semantic Kernel and OpenAI. It provides
a browser-based chat interface, JWT login, HubSpot OAuth, contact operations,
and resume parsing that can create and associate a candidate in HubSpot.

## Features

- Chat with an AI CRM assistant through streaming responses
- Create, find, and update HubSpot contacts through Semantic Kernel tools
- Connect a user account to HubSpot through OAuth 2.0
- Store and refresh HubSpot access tokens
- Upload PDF or Word resumes and create an associated HubSpot contact
- Authenticate users with JWT bearer tokens
- Use SQL Server Entity Framework Core storage

## Technology

- ASP.NET Core Web API and static web UI
- .NET 9
- Entity Framework Core 8 / SQL Server
- Microsoft Semantic Kernel
- OpenAI chat completions
- HubSpot CRM REST API
- PdfPig and Open XML for resume text extraction
- JWT bearer authentication

## Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- SQL Server instance
- OpenAI API access
- HubSpot developer account and app

## Configuration

Configure the application with environment variables or .NET user secrets.
Do not commit real credentials to source control.

```bash
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<sql-server-connection-string>"
dotnet user-secrets set "Jwt:Key" "<jwt-signing-key>"
dotnet user-secrets set "OpenAI:Model" "gpt-4o-mini"
dotnet user-secrets set "OpenAI:ApiKey" "<openai-api-key>"
dotnet user-secrets set "HubSpot:ClientId" "<hubspot-client-id>"
dotnet user-secrets set "HubSpot:ClientSecret" "<hubspot-client-secret>"
dotnet user-secrets set "HubSpot:RedirectUri" "https://localhost:7166/api/HubSpot/callback"
dotnet user-secrets set "HubSpot:Scopes" "<space-separated-hubspot-scopes>"
```

Register the redirect URI above, or a deployment-specific URI, in your
HubSpot app. The OAuth callback route is:

```text
/api/HubSpot/callback
```

## Run locally

Restore dependencies and start the application:

```bash
dotnet restore
dotnet run
```

Open `https://localhost:7166` or `http://localhost:5042`, depending on the
launch profile selected.

The static UI is served from `wwwroot/index.html`.

## API overview

| Method | Route | Description |
| --- | --- | --- |
| `POST` | `/api/HubSpot/login` | Authenticate a user and return a JWT |
| `GET` | `/api/HubSpot/connect?userId=<id>` | Start the HubSpot OAuth flow |
| `GET` | `/api/HubSpot/callback` | Handle the HubSpot OAuth callback |
| `POST` | `/api/chat/stream` | Stream an AI CRM response; JWT required |
| `POST` | `/api/chat/upload` | Upload a resume and create an associated HubSpot contact; JWT required |

Send JWT-protected requests with:

```text
Authorization: Bearer <jwt>
```

## Chat request example

```bash
curl -N https://localhost:7166/api/chat/stream \
  -H "Authorization: Bearer <jwt>" \
  -H "Content-Type: application/json" \
  -d '{"message":"Create a contact named Ada Lovelace with email ada@example.com"}'
```

## Resume upload example

```bash
curl https://localhost:7166/api/chat/upload \
  -H "Authorization: Bearer <jwt>" \
  -F "file=@resume.pdf"
```

## Database

The application uses `AppDbContext` and expects SQL Server tables for users and
HubSpot tokens. Configure `ConnectionStrings:DefaultConnection` before startup.
If you use migrations, create and apply them with:

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

## Security

- Keep database credentials, JWT keys, OpenAI API keys, and HubSpot secrets out
  of `appsettings.json`, source control, and logs.
- Rotate any credential that has already been committed or exposed.
- Use HTTPS and restrictive CORS origins in production.
- Review authorization requirements before exposing CRM endpoints publicly.

## License

This project is licensed under the [MIT License](LICENSE.txt).
