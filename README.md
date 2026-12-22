# Gestão de Estoque API (.NET 10)

API REST desenvolvida em **C# / .NET 10** com arquitetura em camadas (Controllers, Services, Repositories), DTOs imutáveis (`record`), validação com `DataAnnotations`, tratamento global de erros com `IExceptionHandler` / `ProblemDetails` e testes de integração com **xUnit** e `WebApplicationFactory`.

## Stack

- .NET 10 (`net10.0`) / ASP.NET Core Web API
- Entity Framework Core InMemory (v10.x)
- xUnit & `Microsoft.AspNetCore.Mvc.Testing` (v10.x)

## Endpoints principais

- `GET /api/produtos` — Lista produtos (suporta `?apenasAtivos=true|false`)
- `GET /api/produtos/{id}` — Consulta produto por ID
- `POST /api/produtos` — Cadastra produto (valida SKU duplicado com `409 Conflict`)
- `PUT /api/produtos/{id}` — Atualiza dados do produto
- `PATCH /api/produtos/{id}/estoque` — Atualiza quantidade em estoque
- `DELETE /api/produtos/{id}` — Remove produto (`204 No Content`)

## Como executar

```bash
dotnet restore
dotnet build
dotnet test
dotnet run --project GestaoEstoque.Api
