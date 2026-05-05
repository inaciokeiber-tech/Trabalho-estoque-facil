using EstoqueFacil.Models;
using EstoqueFacil.Repositories;

namespace EstoqueFacil.Services;

// Service mantem regras de negocio e validacao de produtos.
public class ProdutoService
{
    private readonly ProdutoRepository _repository = new();

    public void Salvar(Produto produto)
    {
        Validar(produto);

        if (produto.Id == 0)
        {
            _repository.Inserir(produto);
            return;
        }

        _repository.Atualizar(produto);
    }

    public List<Produto> Listar() => _repository.Listar();
    public Produto? BuscarPorId(int id) => _repository.BuscarPorId(id);
    public List<Produto> PesquisarPorNome(string nome) => _repository.PesquisarPorNome(nome);
    public void Excluir(int id) => _repository.Excluir(id);

    private static void Validar(Produto produto)
    {
        // Validacoes importantes de entrada antes de salvar no banco.
        if (string.IsNullOrWhiteSpace(produto.Nome))
            throw new ArgumentException("Nome do produto e obrigatorio.");

        if (string.IsNullOrWhiteSpace(produto.Categoria))
            throw new ArgumentException("Categoria e obrigatoria.");

        if (produto.Preco <= 0)
            throw new ArgumentException("Preco deve ser maior que zero.");

        if (produto.Quantidade < 0)
            throw new ArgumentException("Quantidade nao pode ser negativa.");
    }
}
