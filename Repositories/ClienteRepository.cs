using EstoqueFacil.Data;
using EstoqueFacil.Models;
using Microsoft.Data.Sqlite;

namespace EstoqueFacil.Repositories;

// Repository centraliza SQL de CRUD de clientes.
public class ClienteRepository
{
    public void Inserir(Cliente cliente)
    {
        const string sql = @"INSERT INTO Clientes (Nome, Telefone, Email)
                             VALUES (@Nome, @Telefone, @Email);";

        using var connection = Database.CriarConexao();
        using var command = new SqliteCommand(sql, connection);
        command.Parameters.AddWithValue("@Nome", cliente.Nome);
        command.Parameters.AddWithValue("@Telefone", cliente.Telefone);
        command.Parameters.AddWithValue("@Email", string.IsNullOrWhiteSpace(cliente.Email) ? DBNull.Value : cliente.Email);
        command.ExecuteNonQuery();
    }

    public List<Cliente> Listar()
    {
        const string sql = "SELECT Id, Nome, Telefone, Email FROM Clientes ORDER BY Nome;";
        var lista = new List<Cliente>();

        using var connection = Database.CriarConexao();
        using var command = new SqliteCommand(sql, connection);
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            lista.Add(new Cliente
            {
                Id = reader.GetInt32(0),
                Nome = reader.GetString(1),
                Telefone = reader.GetString(2),
                Email = reader.IsDBNull(3) ? string.Empty : reader.GetString(3)
            });
        }

        return lista;
    }

    public Cliente? BuscarPorId(int id)
    {
        const string sql = "SELECT Id, Nome, Telefone, Email FROM Clientes WHERE Id = @Id;";

        using var connection = Database.CriarConexao();
        using var command = new SqliteCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", id);
        using var reader = command.ExecuteReader();

        if (!reader.Read())
        {
            return null;
        }

        return new Cliente
        {
            Id = reader.GetInt32(0),
            Nome = reader.GetString(1),
            Telefone = reader.GetString(2),
            Email = reader.IsDBNull(3) ? string.Empty : reader.GetString(3)
        };
    }

    public void Atualizar(Cliente cliente)
    {
        const string sql = @"UPDATE Clientes
                             SET Nome = @Nome, Telefone = @Telefone, Email = @Email
                             WHERE Id = @Id;";

        using var connection = Database.CriarConexao();
        using var command = new SqliteCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", cliente.Id);
        command.Parameters.AddWithValue("@Nome", cliente.Nome);
        command.Parameters.AddWithValue("@Telefone", cliente.Telefone);
        command.Parameters.AddWithValue("@Email", string.IsNullOrWhiteSpace(cliente.Email) ? DBNull.Value : cliente.Email);
        command.ExecuteNonQuery();
    }

    public void Excluir(int id)
    {
        const string sql = "DELETE FROM Clientes WHERE Id = @Id;";

        using var connection = Database.CriarConexao();
        using var command = new SqliteCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", id);
        command.ExecuteNonQuery();
    }

    public List<Cliente> PesquisarPorNome(string nome)
    {
        const string sql = @"SELECT Id, Nome, Telefone, Email
                             FROM Clientes
                             WHERE Nome LIKE @Nome
                             ORDER BY Nome;";

        var lista = new List<Cliente>();
        using var connection = Database.CriarConexao();
        using var command = new SqliteCommand(sql, connection);
        command.Parameters.AddWithValue("@Nome", $"%{nome}%");
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            lista.Add(new Cliente
            {
                Id = reader.GetInt32(0),
                Nome = reader.GetString(1),
                Telefone = reader.GetString(2),
                Email = reader.IsDBNull(3) ? string.Empty : reader.GetString(3)
            });
        }

        return lista;
    }
}
