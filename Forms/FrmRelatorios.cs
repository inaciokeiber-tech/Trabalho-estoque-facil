using System.Drawing;
using EstoqueFacil.Services;

namespace EstoqueFacil.Forms;

public class FrmRelatorios : Form
{
    private readonly ProdutoService _produtoService = new();
    private readonly VendaService _vendaService = new();

    private readonly DataGridView dgvEstoqueBaixo = new() { ReadOnly = true, AutoGenerateColumns = true };
    private readonly DataGridView dgvVendas = new() { ReadOnly = true, AutoGenerateColumns = true };
    private readonly Label lblTotalGeral = new() { Font = new Font("Segoe UI", 10, FontStyle.Bold), AutoSize = false, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };

    public FrmRelatorios()
    {
        Text = "Relatórios";
        Width = 950;
        Height = 620;
        StartPosition = FormStartPosition.CenterParent;
        AutoScaleMode = AutoScaleMode.Font;
        Padding = new Padding(12);

        InicializarLayout();
        CarregarRelatorios();
    }

    private void InicializarLayout()
    {
        var lblEstoque = new Label
        {
            Text = "Produtos com estoque baixo (<= 5)",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            AutoSize = false,
            Margin = new Padding(0, 0, 0, 4)
        };
        var lblVendasTitulo = new Label
        {
            Text = "Vendas realizadas",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            AutoSize = false,
            Margin = new Padding(0, 8, 0, 4)
        };

        dgvEstoqueBaixo.Dock = DockStyle.Fill;
        dgvEstoqueBaixo.Margin = new Padding(0, 0, 0, 0);
        dgvVendas.Dock = DockStyle.Fill;
        dgvVendas.Margin = new Padding(0, 0, 0, 0);

        var grid = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            GrowStyle = TableLayoutPanelGrowStyle.FixedSize,
            Padding = new Padding(0)
        };
        FormLayout.DefinirColunas(grid, new ColumnStyle(SizeType.Percent, 100f));
        FormLayout.DefinirLinhas(grid,
            new RowStyle(SizeType.Absolute, 28),
            new RowStyle(SizeType.Percent, 42f),
            new RowStyle(SizeType.Absolute, 32),
            new RowStyle(SizeType.Percent, 58f),
            new RowStyle(SizeType.Absolute, 36));

        grid.Controls.Add(lblEstoque, 0, 0);
        grid.Controls.Add(dgvEstoqueBaixo, 0, 1);
        grid.Controls.Add(lblVendasTitulo, 0, 2);
        grid.Controls.Add(dgvVendas, 0, 3);
        grid.Controls.Add(lblTotalGeral, 0, 4);

        Controls.Add(grid);
    }

    private void CarregarRelatorios()
    {
        try
        {
            var estoqueBaixo = _produtoService.Listar().Where(p => p.Quantidade <= 5).ToList();
            var vendas = _vendaService.ListarVendas();

            dgvEstoqueBaixo.DataSource = estoqueBaixo;
            dgvVendas.DataSource = vendas;
            lblTotalGeral.Text = $"Total geral vendido: {vendas.Sum(v => v.ValorTotal):C}";
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
