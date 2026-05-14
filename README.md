# CRUD Produtos API

API REST desenvolvida em C# com ASP.NET Core utilizando arquitetura em camadas, Entity Framework Core e Swagger para documentação e testes dos endpoints.

---

# 🚀 Tecnologias Utilizadas

- C#
- ASP.NET Core 8
- Entity Framework Core
- Swagger / OpenAPI
- InMemory Database
- Arquitetura em Camadas
- Repository Pattern
- Dependency Injection

---

# 📁 Arquitetura do Projeto

```text
CrudProdutos
│
├── CrudProdutos.API
│   ├── Controllers
│   └── Program.cs
│
├── CrudProdutos.Application
│
├── CrudProdutos.Domain
│   ├── Entities
│   └── Interfaces
│
└── CrudProdutos.Infrastructure
    ├── Data
    └── Repositories
```

---

# 📌 Estrutura das Camadas

## API
Responsável pelos endpoints HTTP e configuração da aplicação.

## Domain
Contém as entidades e contratos/interfaces da aplicação.

## Infrastructure
Responsável pelo acesso a dados e implementação do Entity Framework Core.

## Application
Camada reservada para regras de negócio, serviços e DTOs.

---

# ✅ Funcionalidades

- Criar produtos
- Listar produtos
- Buscar produto por ID
- Atualizar produtos
- Remover produtos

---

# 📦 Modelo de Produto

```json
{
  "id": 1,
  "nome": "Notebook",
  "preco": 4500,
  "estoque": 10
}
```

---

# 🌐 Endpoints

## GET - Listar produtos

```http
GET /api/produtos
```

---

## GET - Buscar produto por ID

```http
GET /api/produtos/{id}
```

---

## POST - Criar produto

```http
POST /api/produtos
```

### Body

```json
{
  "nome": "Mouse Gamer",
  "preco": 199.90,
  "estoque": 5
}
```

---

## PUT - Atualizar produto

```http
PUT /api/produtos/{id}
```

### Body

```json
{
  "id": 1,
  "nome": "Mouse Gamer RGB",
  "preco": 249.90,
  "estoque": 8
}
```

---

## DELETE - Remover produto

```http
DELETE /api/produtos/{id}
```

---

# ▶️ Como Executar o Projeto

## 1. Clonar o repositório

```bash
git clone https://github.com/seu-usuario/crud-produtos.git
```

---

## 2. Abrir no Visual Studio

Abra a solution:

```text
CrudProdutos.sln
```

---

## 3. Restaurar pacotes NuGet

O Visual Studio fará isso automaticamente.

Ou utilize:

```bash
dotnet restore
```

---

## 4. Executar a aplicação

Pressione:

```text
F5
```

ou execute:

```bash
dotnet run
```

---

# 📄 Swagger

Ao iniciar a aplicação, o Swagger estará disponível em:

```text
https://localhost:xxxx/swagger
```

---

# 💾 Banco de Dados

O projeto utiliza:

```text
Entity Framework Core InMemory
```

Portanto:

- não é necessário instalar SQL Server
- os dados são armazenados apenas em memória
- os dados são perdidos ao encerrar a aplicação

---

# 🧠 Conceitos Aplicados

- API REST
- CRUD
- Programação Assíncrona
- Repository Pattern
- Injeção de Dependência
- Arquitetura em Camadas
- Entity Framework Core
- Swagger/OpenAPI

---
# 👨‍💻 Autor

Vitor Gonçalves de Oliveira
