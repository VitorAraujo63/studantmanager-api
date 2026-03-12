# StudentManager API

API RESTful desenvolvida em **C# com ASP.NET Core (.NET 8)** para gerenciamento de estudantes. O projeto implementa operações de **CRUD completo** para alunos, com validações de e-mail institucional e regras de negócio aplicadas na camada de serviço.

---

## Tecnologias Utilizadas

| Tecnologia | Versão | Descrição |
|---|---|---|
| .NET | 8.0 | Framework principal |
| ASP.NET Core | 8.0 | Framework Web API |
| Entity Framework Core | 8.0.0 | ORM para acesso ao banco de dados |
| Pomelo.EntityFrameworkCore.MySql | 8.0.2 | Provider MySQL para EF Core |
| Swashbuckle (Swagger) | 6.6.2 | Documentação interativa da API |
| MySQL | — | Banco de dados relacional |

---

## Estrutura do Projeto

```
StudentManager/
├── Controllers/
│   └── StudentsController.cs       # Endpoints REST da API
├── Data/
│   └── Contexts/
│       └── Context.cs              # DbContext do Entity Framework
├── DTO/
│   └── studentDTO.cs               # Data Transfer Object para entrada de dados
├── Entities/
│   ├── EntityBase.cs               # Classe base com campos comuns (id, datas)
│   └── Student.cs                  # Entidade de Estudante
├── Interfaces/
│   ├── IRepositories/
│   │   └── IStudentRepository.cs   # Contrato do repositório
│   └── IServices/
│       └── IStudentService.cs      # Contrato do serviço
├── Migrations/                     # Migrações do Entity Framework
├── Repositories/
│   └── StudentRepository.cs        # Acesso e persistência no banco de dados
├── Services/
│   └── StudentService.cs           # Regras de negócio e validações
├── appsettings.json                # Configurações da aplicação
├── appsettings.Development.json
└── Program.cs                      # Ponto de entrada e configuração da aplicação
```

---

## Arquitetura

O projeto segue o padrão de arquitetura em camadas com **injeção de dependência**, separando as responsabilidades em:

```
Controller  →  Service  →  Repository  →  Banco de Dados (MySQL)
```

- **Controller**: Recebe as requisições HTTP e delega ao Service.
- **Service**: Contém as regras de negócio e validações (e-mail, nome, unicidade).
- **Repository**: Realiza as operações de persistência via EF Core.
- **Interfaces**: Definem os contratos entre camadas, favorecendo desacoplamento e testabilidade.

---

## Modelo de Dados

### `Student`

| Campo | Tipo | Descrição |
|---|---|---|
| `id` | `int` | Identificador único (herdado de `EntityBase`) |
| `firstName` | `string` | Primeiro nome do aluno |
| `lastName` | `string` | Sobrenome do aluno |
| `email` | `string` | E-mail institucional do aluno |
| `course` | `string` | Curso do aluno |
| `createdAt` | `DateTime` | Data de criação (herdado de `EntityBase`) |
| `removedAt` | `DateTime?` | Data de remoção, nullable (herdado de `EntityBase`) |

### `studentDTO` (entrada de dados)

| Campo | Tipo | Descrição |
|---|---|---|
| `firstName` | `string` | Primeiro nome do aluno |
| `lastName` | `string` | Sobrenome do aluno |
| `email` | `string` | E-mail institucional (`@faculdade.edu`) |
| `course` | `string` | Curso do aluno |

---

## Endpoints da API

Base URL: `http://localhost:{porta}/Students`

| Método | Rota | Descrição |
|---|---|---|
| `GET` | `/Students/getStudents` | Retorna todos os estudantes cadastrados |
| `GET` | `/Students/getStudentById/{id}` | Busca um estudante pelo ID |
| `POST` | `/Students/createStudent` | Cadastra um novo estudante |
| `PUT` | `/Students/updateStudent/{id}` | Atualiza os dados de um estudante |
| `DELETE` | `/Students/deleteStudent/{id}` | Remove um estudante |

### Exemplos de Requisição

#### Criar Estudante
```http
POST /Students/createStudent
Content-Type: application/json

{
  "firstName": "João",
  "lastName": "Silva",
  "email": "joao.silva@faculdade.edu",
  "course": "Ciência da Computação"
}
```

#### Atualizar Estudante
```http
PUT /Students/updateStudent/1
Content-Type: application/json

{
  "firstName": "João",
  "lastName": "Souza",
  "email": "joao.souza@faculdade.edu",
  "course": "Engenharia de Software"
}
```

#### Deletar Estudante
```http
DELETE /Students/deleteStudent/1
```

---

## Pre-requisitos

- [.NET SDK 8.0](https://dotnet.microsoft.com/download/dotnet/8.0)
- [MySQL Server](https://dev.mysql.com/downloads/mysql/) (rodando localmente na porta `3306`)
- [Entity Framework Core CLI](https://learn.microsoft.com/en-us/ef/core/cli/dotnet) (para migrações)

---

## Como Executar

### 1. Clone o repositório

```bash
git clone https://github.com/seu-usuario/student-manager.git
cd student-manager/StudentManager
```

### 2. Configure o banco de dados

Edite o arquivo `appsettings.json` com suas credenciais do MySQL:

```json
{
  "ConnectionStrings": {
    "default": "server=localhost; port=3306; database=StudentManager; user=root; password='SUA_SENHA'; Persist Security Info=False; Convert Zero Datetime=True"
  }
}
```

### 3. Aplique as migrações

```bash
dotnet ef database update
```

> Isso criará automaticamente o banco de dados `StudentManager` e a tabela `Students` no MySQL.

### 4. Execute a aplicação

```bash
dotnet run
```

A aplicação estará disponível em: `https://localhost:{porta}`

### 5. Acesse o Swagger

Com a aplicação rodando em ambiente de desenvolvimento, acesse a interface interativa da API:

```
https://localhost:{porta}/swagger
```

---

## Gerando Novas Migrações

Se você modificar alguma entidade, gere uma nova migração com:

```bash
dotnet ef migrations add NomeDaMigracao
dotnet ef database update
```

---

## Validacoes de Negocio

| Operação | Validação |
|---|---|
| Criar Estudante | `firstName` é obrigatório e deve ter no máximo 50 caracteres |
| Criar Estudante | O e-mail deve conter o domínio `@faculdade.edu` |
| Criar Estudante | O e-mail não pode estar já cadastrado (unicidade) |
| Atualizar Estudante | O estudante deve existir no banco de dados |
| Deletar Estudante | O estudante deve existir no banco de dados |

---

## Licença

Este projeto é um estudo prático de desenvolvimento de APIs com C# e .NET 8. Fique à vontade para utilizá-lo como referência.
