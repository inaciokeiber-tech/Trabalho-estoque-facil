# EstoqueF?cil

Projeto desktop did?tico para a UC12 do curso T?cnico em Inform?tica, com foco em orienta??o a objetos, manuten??o, CRUD, eventos de formul?rio, valida??es e persist?ncia em banco local.

**Documenta??o completa (t?cnica e operacional):** [DOCUMENTACAO.md](DOCUMENTACAO.md) ? **Manual do usu?rio:** [Manual_Usuario.md](Manual_Usuario.md)

## Tecnologias utilizadas

- C#
- .NET 8
- Windows Forms
- SQLite
- NuGet: `Microsoft.Data.Sqlite`
- Compat?vel com Visual Studio 2022

## Como executar

1. Abra um terminal na pasta do projeto.
2. Execute:

```bash
dotnet restore
dotnet build
dotnet run
```

O arquivo `estoque.db` ? criado automaticamente na primeira execu??o, junto com as tabelas necess?rias.

## Login padr?o

- Usu?rio: `admin`
- Senha: `admin`

## Estrutura de pastas

- `Models`: entidades de dom?nio (`Produto`, `Cliente`, `Venda`, `ItemVenda`)
- `Data`: configura??o do banco SQLite (`Database`)
- `Repositories`: acesso a dados com SQL parametrizado
- `Services`: regras de neg?cio e valida??es
- `Forms`: telas do sistema criadas programaticamente
- `Utils`: utilit?rios (reservado para expans?o)

## Funcionalidades

- Login simples
- CRUD completo de produtos
- CRUD completo de clientes
- Registro de vendas com m?ltiplos itens
- Atualiza??o autom?tica de estoque ap?s venda
- Bloqueio de venda com estoque insuficiente
- Relat?rios de estoque baixo e vendas realizadas
- Tela Sobre com informa??es do sistema

## Fluxo do sistema

1. `Program.cs` inicia a aplica??o.
2. `Database.CriarBanco()` cria banco e tabelas automaticamente.
3. Abre `FrmLogin`.
4. Login v?lido abre `FrmPrincipal`.
5. Menu principal acessa Produtos, Clientes, Vendas, Relat?rios e Sobre.

## Conceitos did?ticos presentes no c?digo

- Classe e objeto
- Repository
- Service
- Conex?o com banco
- CRUD
- Evento de bot?o
- DataGridView
- Valida??o de dados
