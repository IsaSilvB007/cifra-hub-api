# cifra-hub-api

CifraHub é uma plicação para gerenciamento de finanças pessoais e empresariais.

## Colaboradores
- Isadora: https://github.com/IsaSilvB007
- Víctor: https://github.com/victorcampesi

## Arquitetura Proposta

```Text
meu-projeto/
├── .github/                  # workflows de CI/CD
├── backend/                  # solução e projetos .NET
│   ├── MeuProjeto.sln
│   └── src/
│       └── MeuProjeto.Api/
├── frontend/                 # aplicação Angular
│   ├── src/
│   ├── angular.json
│   └── package.json
├── .gitignore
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