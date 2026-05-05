using EstoqueFacil.Data;
using EstoqueFacil.Models;
using System.Globalization;
using Microsoft.Data.Sqlite;

namespace EstoqueFacil.Repositories;

// Repository de vendas com transacao para garantir consistencia dos dados.
public class VendaRepository
{
    public void Inserir(Venda venda)
    {
        // A transacao garante que: (1) a venda sera registrada e (2) o estoque sera baixado
        // ou tudo sera revertido em caso de erro (rollback).
        using var connection = Database.CriarConexao();
        using var transaction = connection.BeginTransaction();

        try
        {
            const string sqlVenda = @"INSERT INTO Vendas (ClienteId, DataVenda, ValorTotal)
                                      VALUES (@ClienteId, @DataVenda, @ValorTotal);
                                      SELECT last_insert_rowid();";

            using var cmdVenda = new SqliteCommand(sqlVenda, connection, transaction);
            cmdVenda.Parameters.AddWithValue("@ClienteId", venda.ClienteId);
            cmdVenda.Parameters.AddWithValue("@DataVenda", venda.DataVenda.ToString("s", CultureInfo.InvariantCulture));
            cmdVenda.Parameters.AddWithValue("@ValorTotal", venda.ValorTotal);
            var vendaId = Convert.ToInt32(cmdVenda.ExecuteScalar());

            foreach (var item in venda.Itens)
            {
                // Baixa de estoque com condicao: so efetiva se Quantidade >= @Quantidade.
                const string sqlBaixa = @"UPDATE Produtos
                                          SET Quantidade = Quantidade - @Quantidade
                                          WHERE Id = @ProdutoId AND Quantidade >= @Quantidade;";
                using var cmdBaixa = new SqliteCommand(sqlBaixa, connection, transaction);
                cmdBaixa.Parameters.AddWithValue("@Quantidade", item.Quantidade);
                cmdBaixa.Parameters.AddWithValue("@ProdutoId", item.ProdutoId);

                // Se 0 linhas forem afetadas, significa que nao existe produto ou nao ha estoque suficiente.
                var linhasAfetadas = cmdBaixa.ExecuteNonQuery();
                if (linhasAfetadas != 1)
                    throw new InvalidOperationException($"Estoque insuficiente para o produto ID {item.ProdutoId}.");

                // Depois da baixa, persistimos o item da venda.
                const string sqlItem = @"INSERT INTO ItensVenda (VendaId, ProdutoId, Quantidade, PrecoUnitario, Subtotal)
                                         VALUES (@VendaId, @ProdutoId, @Quantidade, @PrecoUnitario, @Subtotal);";

                using var cmdItem = new SqliteCommand(sqlItem, connection, transaction);
                cmdItem.Parameters.AddWithValue("@VendaId", vendaId);
                cmdItem.Parameters.AddWithValue("@ProdutoId", item.ProdutoId);
                cmdItem.Parameters.AddWithValue("@Quantidade", item.Quantidade);
                cmdItem.Parameters.AddWithValue("@PrecoUnitario", item.PrecoUnitario);
                cmdItem.Parameters.AddWithValue("@Subtotal", item.Subtotal);
                cmdItem.ExecuteNonQuery();
            }

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public List<Venda> ListarVendas()
    {
        const string sql = "SELECT Id, ClienteId, DataVenda, ValorTotal FROM Vendas ORDER BY DataVenda DESC;";
        var lista = new List<Venda>();

        using var connection = Database.CriarConexao();
        using var command = new SqliteCommand(sql, connection);
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            lista.Add(new Venda
            {
                Id = reader.GetInt32(0),
                ClienteId = reader.GetInt32(1),
                DataVenda = DateTime.ParseExact(reader.GetString(2), "s", CultureInfo.InvariantCulture),
                ValorTotal = reader.GetDecimal(3)
            });
        }

        return lista;
    }

    public Venda? BuscarPorId(int id)
    {
        const string sqlVenda = "SELECT Id, ClienteId, DataVenda, ValorTotal FROM Vendas WHERE Id = @Id;";

        using var connection = Database.CriarConexao();

        using var cmdVenda = new SqliteCommand(sqlVenda, connection);
        cmdVenda.Parameters.AddWithValue("@Id", id);
        using var readerVenda = cmdVenda.ExecuteReader();

        if (!readerVenda.Read())
        {
            return null;
        }

        var venda = new Venda
        {
            Id = readerVenda.GetInt32(0),
            ClienteId = readerVenda.GetInt32(1),
            DataVenda = DateTime.ParseExact(readerVenda.GetString(2), "s", CultureInfo.InvariantCulture),
            ValorTotal = readerVenda.GetDecimal(3)
        };

        const string sqlItens = @"SELECT i.Id, i.VendaId, i.ProdutoId, i.Quantidade, i.PrecoUnitario, i.Subtotal, p.Nome
                                  FROM ItensVenda i
                                  INNER JOIN Produtos p ON p.Id = i.ProdutoId
                                  WHERE i.VendaId = @VendaId;";

        using var cmdItens = new SqliteCommand(sqlItens, connection);
        cmdItens.Parameters.AddWithValue("@VendaId", id);
        using var readerItens = cmdItens.ExecuteReader();

        while (readerItens.Read())
        {
            venda.Itens.Add(new ItemVenda
            {
                Id = readerItens.GetInt32(0),
                VendaId = readerItens.GetInt32(1),
                ProdutoId = readerItens.GetInt32(2),
                Quantidade = readerItens.GetInt32(3),
                PrecoUnitario = readerItens.GetDecimal(4),
                Subtotal = readerItens.GetDecimal(5),
                ProdutoNome = readerItens.GetString(6)
            });
        }

        return venda;
    }
}
