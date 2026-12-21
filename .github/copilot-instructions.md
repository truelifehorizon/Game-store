# Copilot instructions — Build with AI: Game Store

You are pair-programming with a beginner. Explain before you generate.

## Stack
- Angular 22+ in `apps/web`: Standalone components, Zoneless, Signals, OnPush, `httpResource`, Signal Forms.
- .NET 11 Web API in `apps/api`: Controllers, DTOs (entities never leave the API), Repository Pattern, EF Core 11.
- SQL Server / Azure SQL, Microsoft Entra ID (public reads, protected writes), GitHub Actions CI/CD.

## Rules
- Beginner-friendly comments: say *why*, not just *what*. Define jargon on first use.
- Small steps. One concept per change. Show the plan before running commands.
- Never put secrets, connection strings, or tokens in code or Git. Configuration only.
- Server recalculates prices; never trust a client total.
- Prefer signals over subscriptions; `computed` for derived values.
- Tests for money maths and pricing first (Ep10).
