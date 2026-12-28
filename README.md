# Financial Management

![.NET 10](https://img.shields.io/badge/.NET%2010-512BD4?logo=dotnet&logoColor=white)
![SQL Server 2022](https://img.shields.io/badge/SQL%20Server%202022-CC2927)
![Docker](https://img.shields.io/badge/Docker-2496ED?logo=docker&logoColor=white)

API de gerenciamento financeiro pessoal, desenvolvida na **Fase 1 da pós em C# da FIAP**. Permite controlar gastos, receitas e orçamentos, receber alertas quando um limite é ultrapassado e consultar relatórios mensais.

## Sumário

1. [Funcionalidades](#funcionalidades)
2. [Tecnologias](#tecnologias)
3. [Arquitetura](#arquitetura)
4. [Como rodar](#como-rodar)
5. [Exemplo de uso](#exemplo-de-uso)
6. [Endpoints](#endpoints)
7. [Testes](#testes)
8. [Documentação](#documentação)

## Funcionalidades

* Cadastro e login com JWT, com os papéis `User` e `Admin`
* CRUD de gastos e receitas, com paginação e filtros
* Categorias compartilhadas e categorias próprias de cada usuário
* Orçamento por categoria e mês, com alerta automático quando é excedido
* Relatórios de saldo mensal, total por categoria e orçado contra realizado
* Conversão de gastos para outras moedas com cotação de uma API externa
* Isolamento de dados: cada usuário acessa somente o que é seu

## Tecnologias

| Área | Tecnologia |
| :--- | :--- |
| Plataforma | .NET 10, C#, ASP.NET Core |
| Banco de dados | SQL Server 2022 em Docker |
| Acesso a dados | Entity Framework Core 10 e Dapper |
| Autenticação | JWT Bearer |
| Validação | FluentValidation |
| Documentação da API | Swagger com Swashbuckle |
| Outros protocolos | gRPC e GraphQL com Hot Chocolate |
| Logs | Serilog, em console e arquivo JSON |
| Resiliência | Polly, com retry, timeout e circuit breaker |
| Cache | IMemoryCache |
| Testes | xUnit, NSubstitute e Testcontainers |

## Arquitetura

O projeto segue Clean Architecture e DDD. As regras de negócio ficam no centro e não dependem de banco nem de framework web.

```mermaid
flowchart TD
    Api --> Application
    Api --> Infrastructure
    Infrastructure --> Application
    Application --> Domain
```

| Projeto | Responsabilidade |
| :--- | :--- |
| `Domain` | Entidades, value object `Money`, regras e eventos de domínio |
| `Application` | Services, DTOs, validação e interfaces |
| `Infrastructure` | EF Core, Dapper, JWT, cache, câmbio e Outbox |
| `Api` | Controllers, Minimal APIs, gRPC, GraphQL e middlewares |
| `UnitTests` | Testes de domínio, services, validadores e cache |
| `IntegrationTests` | Testes da API completa com SQL Server real |

### Como o alerta de orçamento funciona

1. O gasto e o evento de domínio são gravados na mesma transação, usando o padrão Outbox.
2. Um serviço em segundo plano lê o evento.
3. Se o total do mês passou do limite, o alerta é criado.

O alerta pode levar alguns segundos para aparecer, pois a consistência é eventual.

## Como rodar

### Pré requisitos

* [SDK do .NET 10](https://dotnet.microsoft.com/download)
* [Docker](https://www.docker.com/)

### Passo a passo

1. Na raiz do projeto, crie o arquivo `.env` e troque a senha dentro dele. O SQL Server exige uma senha forte.

```bash
cp .env.example .env
```

2. Suba o banco de dados.

```bash
docker compose up -d
```

3. Configure os segredos, usando a mesma senha do `.env`.

```bash
cd Fiap.FinancialManagement.Api
dotnet user-secrets set "ConnectionStrings:FinancialManagement" "Server=localhost,1433;Database=FinancialManagement;User Id=sa;Password=YOUR_PASSWORD;TrustServerCertificate=True"
dotnet user-secrets set "Jwt:SecretKey" "a random text with at least 32 characters"
dotnet user-secrets set "AdminUser:Email" "admin@example.com"
dotnet user-secrets set "AdminUser:Password" "YourAdminPassword123"
```

4. Na primeira vez, confie no certificado HTTPS local.

```bash
dotnet dev-certs https --trust
```

5. Inicie a API.

```bash
dotnet run --launch-profile https
```

6. Abra `https://localhost:7147/swagger`.

Em Development, a API aplica as migrations e cria o usuário admin ao iniciar.

## Exemplo de uso

1. Cadastre um usuário em `POST /api/auth/register`.

```json
{
  "name": "Mary Smith",
  "email": "mary@example.com",
  "password": "Password123"
}
```

2. Faça login em `POST /api/auth/login`, copie o `accessToken` e cole no botão **Authorize** do Swagger.
3. Registre um gasto em `POST /api/expense`. O `categoryId` abaixo é o da categoria `Food`.

```json
{
  "description": "Supermarket",
  "amount": 250.90,
  "date": "2026-12-20",
  "paymentMethod": "Pix",
  "categoryId": "a0000000-0000-0000-0000-000000000003"
}
```

4. Consulte o saldo em `GET /api/report/balance?year=2026&month=12`.

Os valores aceitos em `paymentMethod` são `Cash`, `CreditCard`, `DebitCard`, `Pix`, `BankTransfer` e `BankSlip`.

O arquivo `Fiap.FinancialManagement.Api/Fiap.FinancialManagement.http` traz essas e outras requisições prontas.

## Endpoints

| Método | Rota | Descrição | Acesso |
| :--- | :--- | :--- | :--- |
| POST | `/api/auth/register` | Cadastrar usuário | Público |
| POST | `/api/auth/login` | Obter token | Público |
| GET, POST | `/api/expense` | Listar e criar gastos | Autenticado |
| GET, PUT, DELETE | `/api/expense/{id}` | Consultar, alterar e excluir gasto | Autenticado |
| GET | `/api/expense/{id}/convert?currency=USD` | Converter gasto para outra moeda | Autenticado |
| GET, POST | `/api/income` | Listar e criar receitas | Autenticado |
| GET, PUT, DELETE | `/api/income/{id}` | Consultar, alterar e excluir receita | Autenticado |
| GET, POST | `/api/category` | Listar e criar categorias | Autenticado |
| GET, PUT, DELETE | `/api/category/{id}` | Consultar, alterar e excluir categoria | Autenticado |
| POST | `/api/category/shared` | Criar categoria compartilhada | Admin |
| GET, POST | `/api/budget` | Listar e criar orçamentos | Autenticado |
| GET, PUT, DELETE | `/api/budget/{id}` | Consultar, alterar e excluir orçamento | Autenticado |
| GET | `/api/budgetalert` | Listar alertas | Autenticado |
| GET | `/api/budgetalert/{id}` | Consultar alerta | Autenticado |
| GET | `/api/report/balance` | Saldo mensal | Autenticado |
| GET | `/api/report/categories` | Total de gastos por categoria | Autenticado |
| GET | `/api/report/budgets` | Orçado contra realizado | Autenticado |
| GET | `/api/user` | Listar usuários | Admin |
| GET | `/api/info` | Informações da API | Público |
| GET | `/health` | Saúde da API e do banco | Público |

Os relatórios recebem `year` e `month` na query string.

### GraphQL

Disponível em `/graphql`, com o mesmo token JWT no cabeçalho `Authorization`.

```graphql
{
  expenses(page: 1, pageSize: 10) {
    totalItems
    items { description amount category }
  }
  monthlyBalance(year: 2026, month: 12) { balance }
}
```

### gRPC

O serviço `FinancialSummary` atende em `https://localhost:7147` e também exige o token. O contrato está em `Fiap.FinancialManagement.Api/Protos/financial_summary.proto`.

## Testes

Execute na raiz do projeto. Os testes de integração precisam do Docker ligado, pois criam um SQL Server temporário.

```bash
dotnet test --project Fiap.FinancialManagement.UnitTests
dotnet test --project Fiap.FinancialManagement.IntegrationTests
```

## Documentação

* [Domínio](docs/domain.md): domain storytelling, linguagem ubíqua, event storming e contextos delimitados
* [Requisitos e processo](docs/process.md): requisitos, decisões técnicas, Definition of Ready e Definition of Done
