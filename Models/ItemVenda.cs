namespace EstoqueFacil.Models;

// Classe que representa um item individual de uma venda.
public class ItemVenda
{
    public int Id { get; set; }
    public int VendaId { get; set; }
    public int ProdutoId { get; set; }
    public int Quantidade { get; set; }
    public decimal PrecoUnitario { get; set; }
    public decimal Subtotal { get; set; }

    // Campos auxiliares para exibição em tela.
    public string ProdutoNome { get; set; } = string.Empty;
}
