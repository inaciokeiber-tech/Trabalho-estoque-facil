namespace EstoqueFacil.Models;

// Classe que representa o cabeçalho de uma venda.
public class Venda
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public DateTime DataVenda { get; set; }
    public decimal ValorTotal { get; set; }
    public List<ItemVenda> Itens { get; set; } = new();
}
