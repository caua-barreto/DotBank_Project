# DOT Bank

Sistema bancário completo em **C# / .NET 10**, em desenvolvimento.

Este é um **projeto de estudo**, para aprender na prática os conceitos de desenvolvimento fullstack com C#/.NET: arquitetura em camadas, Web API, Entity Framework Core, banco relacional e front-end com Blazor. A IA (Claude) foi usada no planejamento, na correção de bugs e também para escrever partes do código, como os services.

> **Estado atual: backend em desenvolvimento.** Entidades, banco de dados e services estão escritos. Só `Customer` já tem controller, ou seja, é a única parte acessível pela API.

## Tecnologias

- .NET 10
- ASP.NET Core Web API
- Blazor WebAssembly
- Entity Framework Core 10 + Npgsql
- PostgreSQL
- xUnit

## Arquitetura

Arquitetura em camadas, com uma única API e um único banco. Cada camada é um projeto da solução.

```
src/
├── Banco.Interface/       Domínio: entidades, enums e contratos dos repositórios
├── Banco.Dtos/            Formatos de dados trocados entre Frontend e Api
├── Banco.Application/     Services (uma classe por operação, em pastas por entidade) e Features (cálculos e configurações)
├── Banco.Infrastructure/  Entity Framework, configurações, migrations e repositórios
├── Banco.Api/             Web API (controllers)
└── Banco.Frontend/        Blazor WebAssembly
tests/
├── Banco.Interface.Tests/
└── Banco.Application.Tests/
```

Caminho de uma requisição:

```
Frontend ──HTTP──► Api ──► Application ──► Infrastructure ──► PostgreSQL
                              └── usa Interface (domínio) ──┘
```
## Escopo planejado

Um sistema bancário com:

- **Clientes** e **contas**
- **Transações**, lançadas manualmente para simular movimentações
- **Transferências** entre contas
- **Empréstimos**
- **Investimentos**

## Situação atual

| Parte | Situação |
|---|---|
| Entidades e enums | Prontos para `Customer`, `Account`, `Transaction`, `Transfer`, `Loan` e `Ticket` (investimento) |
| Banco de dados | Configurações do EF, repositórios e migrations das 6 entidades |
| DTOs e services | Escritos para as 6 entidades |
| Controllers | Apenas `Customer` |
| Rendimento da poupança | Cálculo escrito, ainda não aplicado às contas |
| Frontend | Não compila: ainda usa os nomes antigos de cliente |
| Testes | Apenas os testes de exemplo do template |

## Regras já implementadas nos services

- Lançar uma transação muda o saldo da conta (`Income` é depósito, `Expense` é saque).
- Transferência sem saldo, ou com conta inativa, é gravada como `Failed`.
- Empréstimo e investimento movimentam o dinheiro de uma conta do mesmo cliente.

Juros do empréstimo e preços dos ativos ficam em `src/Banco.Api/configs.json`. **São valores fictícios**, assim como os demais fatores do arquivo.

## Próximas etapas

1. Criar os controllers de `Account`, `Transaction`, `Transfer`, `Loan` e `Ticket`
2. Tratar `InvalidOperationException` no controller de `Customer` (hoje CPF ou e-mail repetido responde com erro 500)
3. Aplicar o rendimento da poupança (precisa de um campo novo em `Account` e de uma migration)
4. Impedir que operações simultâneas na mesma conta se sobreponham
5. Atualizar o Frontend
6. Escrever testes das regras do domínio e dos services

## Como rodar

Requisitos: .NET SDK 10 e PostgreSQL instalado localmente.

**1. Banco de dados**

```bash
sudo -u postgres psql -c "CREATE USER banco_user WITH PASSWORD 'banco_dev';"
sudo -u postgres psql -c "CREATE DATABASE banco_db OWNER banco_user;"
```

A connection string de desenvolvimento está em `src/Banco.Api/appsettings.Development.json`. A senha acima é só para uso local.

**2. Migrations**

```bash
dotnet tool install --global dotnet-ef --version 10.0.16
dotnet ef database update -p src/Banco.Infrastructure -s src/Banco.Api
```

**3. API**

```bash
dotnet run --project src/Banco.Api --launch-profile http   # http://localhost:5033
```

Para testar os endpoints pelo navegador: <http://localhost:5033/swagger>

Para criar uma nova migration depois de alterar uma entidade:

```bash
dotnet ef migrations add NomeDaMudanca -p src/Banco.Infrastructure -s src/Banco.Api
dotnet ef database update              -p src/Banco.Infrastructure -s src/Banco.Api
```

> O Frontend ainda não roda, pois depende da atualização mencionada acima.
