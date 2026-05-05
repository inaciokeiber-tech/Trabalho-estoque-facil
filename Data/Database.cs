using Microsoft.Data.Sqlite;

namespace EstoqueFacil.Data;

// Classe responsavel por configurar conexao e estrutura do banco SQLite.
public static class Database
{
    private static readonly string DbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "estoque.db");
    public static string ConnectionString => $"Data Source={DbPath}";

    /// <summary>
    /// Cria e abre uma conexao SQLite ja com a configuracao recomendada para o projeto.
    /// </summary>
    public static SqliteConnection CriarConexao()
    {
        var connection = new SqliteConnection(ConnectionString);
        connection.Open();

        // Garante que chaves estrangeiras sejam respeitadas durante execucoes do app.
        using var command = connection.CreateCommand();
        command.CommandText = "PRAGMA foreign_keys = ON;";
        command.ExecuteNonQuery();

        return connection;
    }

    // Cria o banco e as tabelas basicas caso ainda nao existam.
    public static void CriarBanco()
    {
        using var connection = CriarConexao();

        var sql = @"
            CREATE TABLE IF NOT EXISTS Produtos (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Nome TEXT NOT NULL,
                Categoria TEXT NOT NULL,
                Preco REAL NOT NULL,
                Quantidade INTEGER NOT NULL
            );

            CREATE TABLE IF NOT EXISTS Clientes (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Nome TEXT NOT NULL,
                Telefone TEXT NOT NULL,
                Email TEXT NULL
            );

            CREATE TABLE IF NOT EXISTS Vendas (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                ClienteId INTEGER NOT NULL,
                DataVenda TEXT NOT NULL,
                ValorTotal REAL NOT NULL,
                FOREIGN KEY (ClienteId) REFERENCES Clientes(Id)
            );

            CREATE TABLE IF NOT EXISTS ItensVenda (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                VendaId INTEGER NOT NULL,
                ProdutoId INTEGER NOT NULL,
                Quantidade INTEGER NOT NULL,
                PrecoUnitario REAL NOT NULL,
                Subtotal REAL NOT NULL,
                FOREIGN KEY (VendaId) REFERENCES Vendas(Id),
                FOREIGN KEY (ProdutoId) REFERENCES Produtos(Id)
            );";

        using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.ExecuteNonQuery();
    }
}
