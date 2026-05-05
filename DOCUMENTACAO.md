# Documentação do Sistema — EstoqueFácil

**Versão do produto:** conforme projeto fonte (.NET 8)  
**Última revisão da documentação:** abril de 2026  

---

## 1. Visão geral

O **EstoqueFácil** é uma aplicação **desktop** para **Windows**, desenvolvida em **C#** com **Windows Forms** e persistência em **SQLite**. O sistema permite cadastro de **produtos** e **clientes**, registro de **vendas** com múltiplos itens, **baixa automática de estoque** e **relatórios** simples (estoque baixo e histórico de vendas).

**Propósito:** projeto didático (ex.: UC12 de cursos técnicos), com ênfase em orientação a objetos, CRUD, eventos de formulário, validações e camada de acesso a dados.

**Escopo explícito:** não há API REST, servidor web nem multiusuário em rede; os dados residem em um arquivo local `estoque.db`. O **login** é fixo no código (`admin` / `admin`), sem tabela de usuários no banco.

---

## 2. Requisitos

| Item | Detalhe |
|--------|---------|
| Sistema operacional | Windows (alvo: `net8.0-windows`) |
| Runtime | [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) para compilar e executar |
| IDE (opcional) | Visual Studio 2022 com carga de trabalho **Desenvolvimento para desktop com .NET** |
| Pacote NuGet | `Microsoft.Data.Sqlite` (versão definida em `EstoqueFacil.csproj`) |

---

## 3. Instalação, compilação e execução

Na pasta raiz do repositório (onde está `EstoqueFacil.csproj`):

```bash
dotnet restore
dotnet build
dotnet run
```

**Primeira execução:** o método `Database.CriarBanco()` cria o arquivo **`estoque.db`** no diretório base da aplicação (normalmente junto ao executável em `bin\Debug\net8.0-windows\` ou `bin\Release\net8.0-windows\`) e aplica o script `CREATE TABLE IF NOT EXISTS` para as tabelas descritas na seção 6.

**Abertura via Visual Studio:** abrir `EstoqueFacil.sln`, definir o projeto como inicial e executar (F5).

---

## 4. Documentação complementar

| Documento | Conteúdo |
|-----------|-----------|
| [README.md](README.md) | Visão rápida, tecnologias, execução e estrutura de pastas |
| [Manual_Usuario.md](Manual_Usuario.md) | Passo a passo operacional para o usuário final |

---

## 5. Arquitetura lógica

O código segue separação em **camadas conceituais**:

```mermaid
flowchart TB
    subgraph apresentacao [Apresentação - Windows Forms]
        Program
        FrmLogin
        FrmPrincipal
        FrmProdutos
        FrmClientes
        FrmVendas
        FrmRelatorios
        FrmSobre
        FormLayout
    end
    subgraph negocio [Negócio - Services]
        ProdutoService
        ClienteService
        VendaService
    end
    subgraph dados [Dados - Repositories e Database]
        ProdutoRepository
        ClienteRepository
        VendaRepository
        Database
    end
    subgraph modelo [Modelo]
        Produto
        Cliente
        Venda
        ItemVenda
    end
    apresentacao --> negocio
    negocio --> dados
    negocio --> modelo
    dados --> modelo
    dados --> SQLite[(estoque.db)]
```

- **Forms:** apenas UI, eventos e orquestração de chamadas aos serviços.  
- **Services:** validações e regras de negócio antes de persistir.  
- **Repositories:** SQL parametrizado e leitura/escrita no SQLite.  
- **Database:** string de conexão e criação do esquema inicial.  
- **Models:** entidades de domínio (POCOs).

**Ponto de entrada:** `Program.cs` inicializa WinForms, chama `Database.CriarBanco()` e abre `FrmLogin`. Após login bem-sucedido, exibe `FrmPrincipal` em modo modal.

---

## 6. Modelo de dados (SQLite)

Todas as chaves primárias são **`INTEGER PRIMARY KEY AUTOINCREMENT`**. Relacionamentos são expressos por chaves estrangeiras no script de criação (o SQLite não exige `PRAGMA foreign_keys = ON` para criação das tabelas; integridade referencial em tempo de execução depende da configuração global do SQLite — o projeto usa FKs declarativamente no DDL).

### 6.1 Tabela `Produtos`

| Coluna | Tipo | Restrição |
|--------|------|-----------|
| Id | INTEGER | PK, autoincremento |
| Nome | TEXT | NOT NULL |
| Categoria | TEXT | NOT NULL |
| Preco | REAL | NOT NULL |
| Quantidade | INTEGER | NOT NULL |

### 6.2 Tabela `Clientes`

| Coluna | Tipo | Restrição |
|--------|------|-----------|
| Id | INTEGER | PK, autoincremento |
| Nome | TEXT | NOT NULL |
| Telefone | TEXT | NOT NULL |
| Email | TEXT | NULL (opcional no banco) |

### 6.3 Tabela `Vendas`

| Coluna | Tipo | Restrição |
|--------|------|-----------|
| Id | INTEGER | PK, autoincremento |
| ClienteId | INTEGER | NOT NULL, FK → Clientes(Id) |
| DataVenda | TEXT | NOT NULL (formato ISO persistido via `DateTime.ToString("s")`) |
| ValorTotal | REAL | NOT NULL |

### 6.4 Tabela `ItensVenda`

| Coluna | Tipo | Restrição |
|--------|------|-----------|
| Id | INTEGER | PK, autoincremento |
| VendaId | INTEGER | NOT NULL, FK → Vendas(Id) |
| ProdutoId | INTEGER | NOT NULL, FK → Produtos(Id) |
| Quantidade | INTEGER | NOT NULL |
| PrecoUnitario | REAL | NOT NULL |
| Subtotal | REAL | NOT NULL |

**Observação:** exclusão de produto ou cliente com vendas vinculadas pode falhar ou gerar dados órfãos dependendo do comportamento do SQLite e de futuras restrições; na versão atual não há exclusão em cascata configurada no DDL.

---

## 7. Módulos funcionais

### 7.1 Login (`FrmLogin`)

- Campos: usuário e senha (máscara em senha).  
- **Credenciais válidas:** `admin` / `admin` (comparação literal no código).  
- Sucesso: oculta o login e abre `FrmPrincipal` em `ShowDialog()`.  
- Falha: `MessageBox` de aviso.

**Limitação de segurança:** não há hash, bloqueio por tentativas nem auditoria de acesso.

### 7.2 Menu principal (`FrmPrincipal`)

Botões que abrem formulários modais: **Produtos**, **Clientes**, **Vendas**, **Relatórios**, **Sobre** e **Sair** (fecha o formulário principal).

### 7.3 Produtos (`FrmProdutos`)

- **CRUD** via `ProdutoService` / `ProdutoRepository`.  
- Grade somente leitura; clique na linha preenche os campos para edição.  
- **Novo:** limpa campos (Id vazio indica inclusão).  
- **Pesquisar:** filtro por nome (`LIKE %termo%`).  
- **Atualizar Lista:** recarrega todos os registros.

### 7.4 Clientes (`FrmClientes`)

- Mesmo padrão de tela que produtos: CRUD, pesquisa por nome, confirmação antes de excluir.  
- E-mail vazio é aceito; se preenchido, validação exige caractere `@` no serviço.

### 7.5 Vendas (`FrmVendas`)

- Seleção de **cliente** e **produto** em `ComboBox`.  
- Exibe **preço** e **estoque** do produto selecionado.  
- **Adicionar Item:** monta lista em memória (`List<ItemVenda>`); valida quantidade > 0 e soma das quantidades do mesmo produto não pode ultrapassar o estoque atual exibido.  
- **Remover Item:** remove linha selecionada da grade temporária.  
- **Finalizar Venda:** monta `Venda` com `DataVenda = DateTime.Now`, `ValorTotal` = soma dos subtotais e persiste via `VendaService.RegistrarVenda`.

Após sucesso, limpa itens, atualiza a grade e **recarrega combos** (estoque dos produtos foi alterado).

### 7.6 Relatórios (`FrmRelatorios`)

- **Estoque baixo:** produtos com `Quantidade <= 5` (constante na UI; filtro em memória sobre `ProdutoService.Listar()`).  
- **Vendas:** lista de `Venda` ordenada por data descendente no repositório.  
- **Total geral vendido:** soma de `ValorTotal` das vendas carregadas.

### 7.7 Sobre (`FrmSobre`)

Exibe texto estático: linguagem, plataforma, banco e finalidade didática.

### 7.8 Layout (`FormLayout`)

Classe estática interna com helpers para `TableLayoutPanel` (definição de colunas/linhas sem duplicar estilos, rótulos alinhados, `Dock`/`Margin` padronizados). Documentada em XML no código para evitar exceções comuns do WinForms ao misturar `ColumnCount` com `ColumnStyles.Add` indevidamente.

---

## 8. Regras de negócio e validações

### 8.1 `ProdutoService.Validar`

- Nome e categoria obrigatórios (não brancos).  
- Preço **>** 0.  
- Quantidade **>=** 0.

### 8.2 `ClienteService.Validar`

- Nome e telefone obrigatórios.  
- Se e-mail informado, deve conter `@` (validação simples).

### 8.3 `VendaService.Validar`

- `ClienteId` > 0.  
- Pelo menos um item.  
- Para cada item: quantidade > 0; produto existente; quantidade **<=** estoque atual lido do repositório (pré-checagem na camada de serviço).

### 8.4 `VendaRepository.Inserir` (transação)

1. Abre **transação** SQLite.  
2. Para cada item, lê `Quantidade` atual do produto; se `item.Quantidade > estoqueAtual`, lança `InvalidOperationException` e faz **rollback**.  
3. Insere cabeçalho em `Vendas` e obtém `last_insert_rowid()`.  
4. Para cada item: insere em `ItensVenda` e executa `UPDATE Produtos SET Quantidade = Quantidade - @Quantidade`.  
5. **Commit** em caso de sucesso.

Assim, há **dupla verificação** de estoque (serviço antes da gravação e repositório dentro da transação), reduzindo inconsistência entre leitura e escrita concorrente em cenários simples.

---

## 9. Fluxos resumidos

**Cadastro ou alteração de produto/cliente:** formulário → montagem do modelo → `Service.Salvar` → validação → `INSERT` ou `UPDATE` no repositório.

**Registro de venda:** formulário → lista de itens em memória → `VendaService.RegistrarVenda` → validação → `VendaRepository.Inserir` (transação: checagem de estoque, insert venda, inserts itens, baixa de estoque).

**Relatórios:** leitura de listas existentes + filtro ou agregação na camada de apresentação.

---

## 10. Persistência e backup

- **Arquivo:** `estoque.db`, caminho: `Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "estoque.db")` (`Database.cs`).  
- **Backup:** copiar o arquivo `estoque.db` com a aplicação **fechada** (ou garantir que não haja escrita em andamento).  
- **Migrações:** não há ferramenta de migrations; alterações de esquema exigem script manual ou evolução de `CriarBanco()` (cuidado com bases já existentes).

---

## 11. Segurança, privacidade e limitações

- Login **embutido** no código; inadequado para ambiente de produção sem refatoração.  
- Sem criptografia de dados em repouso no SQLite além do que o SO oferecer ao arquivo.  
- Sem perfis de usuário, permissões granulares ou log de alterações.  
- Exclusão de registros pode impactar integridade se existirem FKs e dados dependentes — avaliar antes de excluir clientes/produtos usados em vendas.  
- Relatório de estoque baixo usa limite **5** fixo no formulário de relatórios.

---

## 12. Estrutura de pastas do código-fonte

| Pasta / arquivo | Responsabilidade |
|-----------------|------------------|
| `Program.cs` | Entrada da aplicação e bootstrap do banco |
| `Data/Database.cs` | Conexão e DDL inicial |
| `Models/` | Entidades `Produto`, `Cliente`, `Venda`, `ItemVenda` |
| `Repositories/` | Acesso SQL a cada agregado |
| `Services/` | Validação e orquestração de persistência |
| `Forms/` | Telas WinForms e `FormLayout` |
| `EstoqueFacil.csproj` | SDK-style project, `UseWindowsForms`, pacote SQLite |

A pasta `Utils/` pode existir como reserva para utilitários futuros (conforme README do projeto).

---

## 13. Glossário

| Termo | Significado |
|-------|-------------|
| CRUD | Create, Read, Update, Delete |
| POCO | Plain Old CLR Object — classe de modelo simples |
| Repository | Padrão que concentra operações de persistência |
| Service | Camada com regras de negócio e validação |

---

## 14. Contato e evolução

Este repositório é voltado a **fins educacionais**. Para evoluções sugeridas (ex.: tabela de usuários, hash de senha, configuração de limite de estoque baixo, relatórios exportáveis, testes automatizados), alinhar requisitos com o responsável pedagógico ou mantenedor do código.

---

*Fim do documento.*
