# ManyChat Back

ManyChat Back is an ASP.NET Core backend for messaging automation and Facebook-page workflows. It includes subscribers, pages, keyword replies, messages, broadcasts, plans, discounts, contact requests, SignalR messaging and Redis-ready services.

## Tech Stack

- ASP.NET Core 9
- Entity Framework Core
- SQL Server
- SignalR
- Redis-ready services
- CQRS-style command/query handlers

## Main Features

- Manage Facebook pages and subscribers.
- Create messages, keyword replies and broadcasts.
- Support scheduled publishing and real-time messaging.
- Handle plans, discounts, rates and contact requests.
- Static frontend dashboard in `frontend/` for portfolio/demo use.

## Run Locally

```bash
dotnet restore ManyChat_back.sln
dotnet build ManyChat_back.sln
dotnet run --project ManyChat_back.API
```

Configure connection strings, mail settings, JWT keys, Facebook app credentials and webhook tokens using environment variables or user secrets. Do not commit production credentials.

## Frontend Demo

The `frontend/` folder contains a static Vercel-ready dashboard shell that can point to a local or deployed API URL.
