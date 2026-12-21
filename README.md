# DOT Bank

Sistema bancário completo em **C# / .NET 10**, em desenvolvimento.

Este é um **projeto de estudo**. Ele está sendo construído com baixo uso de IA, de propósito (Limitado a Planejamento e Correção de bugs), para aprender na prática os conceitos de desenvolvimento fullstack com C#/.NET: arquitetura em camadas, Web API, Entity Framework Core, banco relacional e front-end com Blazor.

> **Estado atual: início do desenvolvimento.** A estrutura em camadas está montada e a primeira entidade (`Customer`) já passou por quase todas as camadas. O restante do sistema ainda será construído.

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
├── Banco.Application/     Casos de uso (serviços)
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
- **Transações**, inseridas manualmente no banco para simular movimentações
- **Transferências** entre contas
- **Empréstimos**
- **Investimentos**

## Situação atual

| Parte | Situação |
|---|---|
| Estrutura de projetos e referências | Pronta |
| `Customer` | Entidade, configuração do EF, repositório, DTOs, serviço e controller escritos; tabela criada no banco |
| `Account` | Entidade escrita; falta o restante das camadas |
| `Transaction`, `Transfer`, `Loan`, `Investment` | Arquivos criados, ainda vazios |
| Frontend | Ainda não atualizado para as entidades atuais |
| Testes | Apenas os testes de exemplo do template |

## Próximas etapas

As próximas etapas são configurar o restante do sistema, entidade por entidade, repetindo o caminho já feito no `Customer`:

1. Configurar o `Account` nas demais camadas (EF Core, repositório, DTOs, serviço, controller e migration)
2. Definir e configurar `Transaction`
3. Definir e configurar `Transfer`, que envolve duas contas e precisa gravar as duas alterações juntas
4. Definir e configurar `Loan` e `Investment`
5. Atualizar o Frontend
6. Escrever testes das regras do domínio e dos serviços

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
dotnet tool install --global dotnet-ek
dotnet ef database update -p src/Banco.Infrastructure -s src/Banco.Api
```

**3. API**

```bash
dotnet run --project src/Banco.Api --launch-profile http   # http://localhost:5033
```

Para criar uma nova migration depois de alterar uma entidade:

```bash
dotnet ef migrations add NomeDaMudanca -p src/Banco.Infrastructure -s src/Banco.Api
dotnet ef database update              -p src/Banco.Infrastructure -s src/Banco.Api
```

> O Frontend ainda não está pronto para rodar, pois depende da atualização mencionada acima.
