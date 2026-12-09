# cifra-hub-api

CifraHub é uma plicação para gerenciamento de finanças pessoais e empresariais.

## Colaboradores
- **Isadora:** https://github.com/IsaSilvB007
- **Víctor:** https://github.com/victorcampesi

## Tecnologias
- Linguagem de Programação: C#
- ORM: Entity Framework Core
- Framework: Angular, ASP.NET Core
- Database: PostgreSQL
- Virtualização: Docker

## Arquitetura Proposta

```Text
cifra-hub-api/                          # Raiz do monorepo
├── .github/                            # Workflows de CI/CD (futuro)
├── backend/
│   ├── cifra-hub-api.slnx
│   └── cifra-hub-api/                  # Projeto ASP.NET Core Web API 
│       ├── Configuration/              # Opções tipadas 
│       ├── Controllers/                # Endpoints HTTP
│       ├── Data/                       # AppDbContext.cs + Migrations/ (EF Core)
│       │   └── Migrations/
│       ├── DTOs/                       # Contratos de entrada e saída
│       ├── Models/                     # Entidades do domínio mapeadas pelo EF Core
│       ├── Properties/
│       ├── Repositories/               # Interfaces + consultas LINQ no AppDbContext
│       ├── Services/                   # Interfaces + regras de negócio
│       ├── appsettings.json
│       ├── appsettings.example.json      # Modelo versionado sem senhas
│       ├── cifra-hub-api.csproj
│       └── Program.cs
├── frontend/                           # Angular 
├── .env.example                        # Modelo versionado das variáveis do Docker
├── docker-compose.yml                  # Container do PostgreSQL 16+
├── .gitignore
├── LICENSE
└── README.md
```

## Como Rodar

- Clone o repositório
```Text
git clone https://github.com/IsaSilvB007/cifra-hub-api.git
```

- Troque para a pasta do projeto
```Text
cd cifra-hub-api/backend
```

- Execute
```Text
dotnet run
```

- Copie o link  que aparecer e o use em alguma UI para api (exemplo: Swagger)
```Text
Exemplo: http://localhost:5016
```