using EstoqueFacil.Models;
using EstoqueFacil.Repositories;

namespace EstoqueFacil.Services;

// Service mantem regras de negocio e validacao de clientes.
public class ClienteService
{
    private readonly ClienteRepository _repository = new();

    public void Salvar(Cliente cliente)
    {
        Validar(cliente);

        if (cliente.Id == 0)
        {
            _repository.Inserir(cliente);
            return;
        }

        _repository.Atualizar(cliente);
    }

    public List<Cliente> Listar() => _repository.Listar();
    public Cliente? BuscarPorId(int id) => _repository.BuscarPorId(id);
    public List<Cliente> PesquisarPorNome(string nome) => _repository.PesquisarPorNome(nome);
    public void Excluir(int id) => _repository.Excluir(id);

    private static void Validar(Cliente cliente)
    {
        if (string.IsNullOrWhiteSpace(cliente.Nome))
            throw new ArgumentException("Nome do cliente e obrigatorio.");

        if (string.IsNullOrWhiteSpace(cliente.Telefone))
            throw new ArgumentException("Telefone e obrigatorio.");

        if (!string.IsNullOrWhiteSpace(cliente.Email) && !cliente.Email.Contains('@'))
            throw new ArgumentException("E-mail invalido. Informe um e-mail contendo @.");
    }
}
