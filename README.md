<div align="center">

# 👕 LojaDeRoupaCrud

### Sistema de Gerenciamento de Loja de Roupas

Aplicação desenvolvida em **ASP.NET Core MVC** utilizando **C#**, **Entity Framework Core**, **SQL Server** e **ASP.NET Core Identity** para autenticação de usuários.

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-Language-239120?style=for-the-badge&logo=csharp&logoColor=white)
![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET_Core-MVC-5C2D91?style=for-the-badge&logo=dotnet)
![Identity](https://img.shields.io/badge/ASP.NET_Core-Identity-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Entity Framework Core](https://img.shields.io/badge/Entity_Framework_Core-512BD4?style=for-the-badge)
![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)
![Bootstrap](https://img.shields.io/badge/Bootstrap-7952B3?style=for-the-badge&logo=bootstrap&logoColor=white)
![Visual Studio](https://img.shields.io/badge/Visual_Studio-5C2D91?style=for-the-badge&logo=visualstudio&logoColor=white)

</div>

---

# 📑 Índice

* [📖 Sobre o Projeto](#-sobre-o-projeto)
* [🚀 Funcionalidades](#-funcionalidades)
* [🔐 Autenticação com Identity](#-autenticação-com-identity)
* [🛠 Tecnologias Utilizadas](#-tecnologias-utilizadas)
* [📦 Pacotes Utilizados](#-pacotes-utilizados)
* [🗄 Banco de Dados](#-banco-de-dados)
* [▶️ Como Executar](#️-como-executar)
* [📁 Estrutura do Projeto](#-estrutura-do-projeto)
* [🎯 Objetivos de Aprendizagem](#-objetivos-de-aprendizagem)
* [👨‍💻 Créditos](#-créditos)

---

# 📖 Sobre o Projeto

O **LojaDeRoupaCrud** é um sistema desenvolvido para fins acadêmicos com o objetivo de aplicar os conceitos do padrão arquitetural **Model-View-Controller (MVC)** utilizando **ASP.NET Core**.

A aplicação permite realizar operações de **CRUD (Create, Read, Update e Delete)** para o gerenciamento das principais informações de uma loja de roupas.

O sistema trabalha com as seguintes entidades:

* 👤 Clientes
* 👨‍💼 Funcionários
* 👕 Produtos
* 🏷️ Marcas
* 🛒 Vendas

A aplicação permite cadastrar, consultar, editar e excluir registros, mantendo as informações armazenadas em um banco de dados **SQL Server** através do **Entity Framework Core**.

Os produtos possuem relacionamento com as marcas cadastradas no sistema.

O projeto também utiliza o **ASP.NET Core Identity** para implementar o sistema de cadastro, login e autenticação de usuários.

---

# 🚀 Funcionalidades

✅ Cadastro de Clientes

✅ Listagem de Clientes

✅ Edição de Clientes

✅ Exclusão de Clientes

✅ Cadastro de Funcionários

✅ Listagem de Funcionários

✅ Edição de Funcionários

✅ Exclusão de Funcionários

✅ Cadastro de Produtos

✅ Listagem de Produtos

✅ Edição de Produtos

✅ Exclusão de Produtos

✅ Relacionamento de Produtos com Marcas

✅ Cadastro de Marcas

✅ Listagem de Marcas

✅ Edição de Marcas

✅ Exclusão de Marcas

✅ Cadastro de Vendas

✅ Listagem de Vendas

✅ Edição de Vendas

✅ Exclusão de Vendas

✅ Cadastro de usuários

✅ Login de usuários

✅ Logout de usuários

✅ Autenticação com ASP.NET Core Identity

✅ Persistência de dados com Entity Framework Core

✅ Integração com SQL Server

---

# 🔐 Autenticação com Identity

O projeto utiliza o **ASP.NET Core Identity** para realizar o gerenciamento e a autenticação dos usuários da aplicação.

Através do Identity, o sistema disponibiliza recursos como:

* Cadastro de usuários
* Login
* Logout
* Armazenamento seguro das credenciais
* Gerenciamento de usuários
* Controle de autenticação
* Proteção de funcionalidades da aplicação

As informações relacionadas à autenticação são armazenadas no banco de dados através das tabelas criadas pelo próprio **ASP.NET Core Identity**.

---

# 🛠 Tecnologias Utilizadas

| Tecnologia            | Descrição                                |
| --------------------- | ---------------------------------------- |
| C#                    | Linguagem principal                      |
| ASP.NET Core MVC      | Arquitetura da aplicação                 |
| ASP.NET Core Identity | Autenticação e gerenciamento de usuários |
| Entity Framework Core | ORM para acesso ao banco                 |
| SQL Server            | Banco de dados                           |
| Razor                 | Construção das páginas                   |
| HTML                  | Estrutura das páginas                    |
| CSS                   | Estilização                              |
| Bootstrap             | Interface responsiva                     |
| Visual Studio         | Ambiente de desenvolvimento              |

---

# 📦 Pacotes Utilizados

O projeto utiliza pacotes do ecossistema **ASP.NET Core** e **Entity Framework Core**, como:

* Microsoft.AspNetCore.Identity.EntityFrameworkCore
* Microsoft.AspNetCore.Identity.UI
* Microsoft.EntityFrameworkCore.SqlServer
* Microsoft.EntityFrameworkCore.Tools
* Microsoft.VisualStudio.Web.CodeGeneration.Design

---

# 🗄 Banco de Dados

A persistência dos dados foi implementada utilizando o **SQL Server**.

O **Entity Framework Core** é responsável pela comunicação entre a aplicação e o banco de dados, permitindo manipular os registros através das Models do projeto.

As principais entidades do sistema são:

```text
Cliente
Funcionario
Produto
Marca
Venda
```

Cada entidade possui sua respectiva tabela no banco de dados, permitindo armazenar e gerenciar as informações necessárias para o funcionamento da loja.

Os **Produtos** possuem relacionamento com as **Marcas** cadastradas no sistema.

Além das tabelas do sistema, o banco também possui as tabelas utilizadas pelo **ASP.NET Core Identity**, como:

```text
AspNetUsers
AspNetRoles
AspNetUserRoles
AspNetUserClaims
AspNetUserLogins
AspNetUserTokens
AspNetRoleClaims
```

A estrutura do banco de dados pode ser criada e atualizada através das **Migrations** do Entity Framework Core.

Para aplicar as migrations, execute:

```powershell
Update-Database
```

---

# ▶️ Como Executar

## 1. Clone o projeto

```bash
git clone https://github.com/Samuel-Ramos-Rodrigues/LojaDeRoupaCrud.git
```

---

## 2. Abra a solução

Abra o projeto utilizando o **Visual Studio**.

---

## 3. Configure a conexão com o banco

Abra o arquivo:

```text
appsettings.json
```

Configure a string de conexão de acordo com o seu **SQL Server**.

Exemplo:

```json
{
  "ConnectionStrings": {
    "LojaDeRoupaCrudContextConnection": "Server=SEU_SERVIDOR;Database=DBLojaRoupaCrud;User Id=SEU_USUARIO;Password=SUA_SENHA;TrustServerCertificate=True"
  }
}
```

---

## 4. Execute as Migrations

Abra o **Console do Gerenciador de Pacotes** no Visual Studio e execute:

```powershell
Update-Database
```

---

## 5. Execute o projeto

Pressione:

```text
F5
```

ou clique no botão **Iniciar** no Visual Studio.

Após iniciar a aplicação, será possível realizar o cadastro de uma conta, efetuar o login e acessar as funcionalidades de gerenciamento da loja.

---

# 📁 Estrutura do Projeto

```text
LojaDeRoupaCrud
│
├── Areas
│   └── Identity
│
├── Controllers
│   ├── ClienteController.cs
│   ├── FuncionarioController.cs
│   ├── HomeController.cs
│   ├── MarcaController.cs
│   ├── ProdutoController.cs
│   └── VendaController.cs
│
├── Models
│   ├── Cliente.cs
│   ├── ErrorViewModel.cs
│   ├── Funcionarios.cs
│   ├── Marca.cs
│   ├── Produtos.cs
│   └── Venda.cs
│
├── Migrations
│
├── Views
│   ├── Cliente
│   ├── Funcionario
│   ├── Home
│   ├── Marca
│   ├── Produto
│   ├── Shared
│   └── Venda
│
├── wwwroot
│   ├── css
│   ├── js
│   └── lib
│
├── appsettings.json
├── Program.cs
└── README.md
```

---

# 🎯 Objetivos de Aprendizagem

Este projeto foi desenvolvido com o propósito de praticar:

* ASP.NET Core
* ASP.NET Core MVC
* Arquitetura MVC
* C#
* CRUD
* Models
* Views
* Controllers
* Razor
* Entity Framework Core
* SQL Server
* Relacionamentos entre entidades
* Migrations
* DbContext
* ASP.NET Core Identity
* Cadastro de usuários
* Login e Logout
* Autenticação
* Bootstrap
* HTML e CSS
* Integração entre aplicação e banco de dados
* Organização de aplicações web

---

# 👨‍💻 Créditos

### Desenvolvedor

**Samuel Tulio Ramos**

---

### Professor

**Wallace Oliveira dos Santos**

---

<div align="center">

### ⭐ Projeto desenvolvido para fins acadêmicos e prática de desenvolvimento web com ASP.NET Core MVC.

</div>
