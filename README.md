# 📚 Livraria API - .NET

API REST desenvolvida em **.NET** para gerenciamento de livros de uma
livraria, contendo CRUD completo, validações de regras de negócio,
documentação via Swagger e organização do domínio com herança entre
classes.

------------------------------------------------------------------------

## 🚀 Tecnologias Utilizadas

-   .NET 8
-   ASP.NET Core Web API
-   Swagger (Swashbuckle)
-   C#
-   Data Annotations

------------------------------------------------------------------------

## 📌 Objetivo do Projeto

Construir uma API para gerenciar livros de uma livraria permitindo:

-   Criar livros
-   Listar todos os livros
-   Buscar livro por ID
-   Atualizar livro
-   Excluir livro

Com validações, regras de negócio e status codes adequados.

------------------------------------------------------------------------

# 📖 Modelo de Dados

## 📘 Book

  Campo       Tipo       Obrigatório   Regras
  ----------- ---------- ------------- ----------------------------------------
  id          GUID       Sim           Gerado automaticamente
  title       string     Sim           Entre 2 e 120 caracteres
  author      string     Sim           Entre 2 e 120 caracteres
  genre       string     Sim           Deve estar na lista de gêneros válidos
  price       decimal    Sim           Maior ou igual a 0
  stock       int        Sim           Maior ou igual a 0
  createdAt   DateTime   Sim           Gerado na criação
  updatedAt   DateTime   Não           Atualizado em edições

------------------------------------------------------------------------

# 📌 Regras de Negócio

-   Não pode existir livro com **mesmo título e autor** (duplicado).
-   `price` não pode ser negativo.
-   `stock` não pode ser negativo.
-   `genre` deve pertencer à lista de gêneros válidos.
-   Ao criar um livro → preencher `CreatedAt`.
-   Ao atualizar um livro → atualizar `UpdatedAt`.

------------------------------------------------------------------------

# 🔗 Endpoints

## ➕ Criar Livro

POST /api/books

## 📚 Listar Todos os Livros

GET /api/books

## 🔍 Buscar Livro por ID

GET /api/books/{id}

## ✏ Atualizar Livro

PUT /api/books/{id}

## ❌ Excluir Livro

DELETE /api/books/{id}

------------------------------------------------------------------------

# 📦 Status Codes Utilizados

  Código   Quando
  -------- --------------------------------------
  200      Consulta ou atualização bem-sucedida
  201      Recurso criado
  204      Exclusão bem-sucedida
  400      Dados inválidos
  404      Recurso não encontrado
  409      Conflito (duplicidade)
  500      Erro interno

------------------------------------------------------------------------

# 🛠 Como Rodar o Projeto

``` bash
git clone https://github.com/seu-usuario/livraria-api.git
cd livraria-api
dotnet restore
dotnet run
```

Swagger disponível em:

https://localhost:5001/swagger

------------------------------------------------------------------------

# 👨‍💻 Autor

Projeto desenvolvido como desafio técnico para prática de API REST com
.NET.
