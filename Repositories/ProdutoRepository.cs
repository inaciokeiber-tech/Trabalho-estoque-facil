using EstoqueFacil.Data;
using EstoqueFacil.Models;
using Microsoft.Data.Sqlite;

namespace EstoqueFacil.Repositories;

// Repository centraliza SQL de CRUD de produtos.
public class ProdutoRepository
{
    public void Inserir(Produto produto)
    {
        const string sql = @"INSERT INTO Produtos (Nome, Categoria, Preco, Quantidade)
                             VALUES (@Nome, @Categoria, @Preco, @Quantidade);";

        using var connection = Database.CriarConexao();
        using var command = new SqliteCommand(sql, connection);
        command.Parameters.AddWithValue("@Nome", produto.Nome);
        command.Parameters.AddWithValue("@Categoria", produto.Categoria);
        command.Parameters.AddWithValue("@Preco", produto.Preco);
        command.Parameters.AddWithValue("@Quantidade", produto.Quantidade);
        command.ExecuteNonQuery();
    }

    public List<Produto> Listar()
    {
        const string sql = "SELECT Id, Nome, Categoria, Preco, Quantidade FROM Produtos ORDER BY Nome;";
        var lista = new List<Produto>();

        using var connection = Database.CriarConexao();
        using var command = new SqliteCommand(sql, connection);
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            lista.Add(new Produto
            {
                Id = reader.GetInt32(0),
                Nome = reader.GetString(1),
                Categoria = reader.GetString(2),
                Preco = reader.GetDecimal(3),
                Quantidade = reader.GetInt32(4)
            });
        }

        return lista;
    }

    public Produto? BuscarPorId(int id)
    {
        const string sql = "SELECT Id, Nome, Categoria, Preco, Quantidade FROM Produtos WHERE Id = @Id;";

        using var connection = Database.CriarConexao();
        using var command = new SqliteCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", id);
        using var reader = command.ExecuteReader();

        if (!reader.Read())
        {
            return null;
        }

        return new Produto
        {
            Id = reader.GetInt32(0),
            Nome = reader.GetString(1),
            Categoria = reader.GetString(2),
            Preco = reader.GetDecimal(3),
            Quantidade = reader.GetInt32(4)
        };
    }

    public void Atualizar(Produto produto)
    {
        const string sql = @"UPDATE Produtos
                             SET Nome = @Nome, Categoria = @Categoria, Preco = @Preco, Quantidade = @Quantidade
                             WHERE Id = @Id;";

        using var connection = Database.CriarConexao();
        using var command = new SqliteCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", produto.Id);
        command.Parameters.AddWithValue("@Nome", produto.Nome);
        command.Parameters.AddWithValue("@Categoria", produto.Categoria);
        command.Parameters.AddWithValue("@Preco", produto.Preco);
        command.Parameters.AddWithValue("@Quantidade", produto.Quantidade);
        command.ExecuteNonQuery();
    }

    public void Excluir(int id)
    {
        const string sql = "DELETE FROM Produtos WHERE Id = @Id;";

        using var connection = Database.CriarConexao();
        using var command = new SqliteCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", id);
        command.ExecuteNonQuery();
    }

    public List<Produto> PesquisarPorNome(string nome)
    {
        const string sql = @"SELECT Id, Nome, Categoria, Preco, Quantidade
                             FROM Produtos
                             WHERE Nome LIKE @Nome
                             ORDER BY Nome;";

        var lista = new List<Produto>();
        using var connection = Database.CriarConexao();
        using var command = new SqliteCommand(sql, connection);
        command.Parameters.AddWithValue("@Nome", $"%{nome}%");
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            lista.Add(new Produto
            {
                Id = reader.GetInt32(0),
                Nome = reader.GetString(1),
                Categoria = reader.GetString(2),
                Preco = reader.GetDecimal(3),
                Quantidade = reader.GetInt32(4)
            });
        }

        return lista;
    }
}
