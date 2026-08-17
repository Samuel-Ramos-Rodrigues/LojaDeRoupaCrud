# LojaDeRoupaCrud — versão corrigida

Projeto ASP.NET Core MVC + Identity + Entity Framework Core + SQL Server.

## Requisitos
- .NET 8 SDK
- SQL Server acessível pela connection string em `appsettings.json`

## Executar
1. Abra `LojaDeRoupaCrud.sln` no Visual Studio 2022.
2. Confirme a connection string em `LojaDeRoupaCrud/appsettings.json`.
3. Restaure os pacotes NuGet.
4. Execute o projeto (`F5` ou `dotnet run`).

A aplicação aplica automaticamente as migrations existentes ao iniciar.

## Correções principais
- Venda agora carrega o produto corretamente.
- Cadastro de venda valida estoque e baixa a quantidade vendida.
- Edição de venda ajusta o estoque corretamente, inclusive ao trocar de produto.
- Exclusão de venda devolve a quantidade ao estoque.
- Exclusão de produto é bloqueada quando existem vendas vinculadas.
- CRUD de produtos calcula o valor do estoque automaticamente.
- Campos numéricos e validações foram reforçados.
- Listagem de vendas mostra produto e valor total.
- Corrigido o formulário de edição de venda para não perder o `ProdutoId`.
- Navegação e textos principais foram traduzidos para português.

> Se estiver usando outro SQL Server, altere somente a connection string.
