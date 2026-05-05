using EstoqueFacil.Models;
using EstoqueFacil.Repositories;

namespace EstoqueFacil.Services;

// Service de vendas valida regras antes de persistir.
public class VendaService
{
    private readonly VendaRepository _vendaRepository = new();
    private readonly ProdutoRepository _produtoRepository = new();

    public void RegistrarVenda(Venda venda)
    {
        Validar(venda);
        _vendaRepository.Inserir(venda);
    }

    public List<Venda> ListarVendas() => _vendaRepository.ListarVendas();
    public Venda? BuscarPorId(int id) => _vendaRepository.BuscarPorId(id);

    private void Validar(Venda venda)
    {
        if (venda.ClienteId <= 0)
            throw new ArgumentException("Selecione um cliente para a venda.");

        if (venda.Itens.Count == 0)
            throw new ArgumentException("A venda deve conter pelo menos um item.");

        foreach (var item in venda.Itens)
        {
            if (item.ProdutoId <= 0)
                throw new ArgumentException("Produto informado e invalido.");

            if (item.Quantidade <= 0)
                throw new ArgumentException("Quantidade vendida deve ser maior que zero.");
        }

        // Se existirem multiplas linhas do mesmo ProdutoId, somamos as quantidades antes de validar o estoque.
        var quantidadesPorProdutoId = venda.Itens
            .GroupBy(i => i.ProdutoId)
            .Select(g => new { ProdutoId = g.Key, QuantidadeTotal = g.Sum(i => i.Quantidade) })
            .ToList();

        foreach (var itemAgrupado in quantidadesPorProdutoId)
        {
            var produto = _produtoRepository.BuscarPorId(itemAgrupado.ProdutoId)
                ?? throw new ArgumentException("Produto informado nao foi encontrado.");

            if (itemAgrupado.QuantidadeTotal > produto.Quantidade)
                throw new ArgumentException($"Estoque insuficiente para o produto {produto.Nome}.");
        }
    }
}
