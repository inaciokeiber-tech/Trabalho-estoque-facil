using System.Drawing;
using EstoqueFacil.Models;
using EstoqueFacil.Services;

namespace EstoqueFacil.Forms;

public class FrmVendas : Form
{
    private readonly ClienteService _clienteService = new();
    private readonly ProdutoService _produtoService = new();
    private readonly VendaService _vendaService = new();

    private readonly ComboBox cmbCliente = new() { Name = "cmbCliente", DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox cmbProduto = new() { Name = "cmbProduto", DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox txtQuantidade = new() { Name = "txtQuantidade" };
    private readonly Label lblPreco = new() { Name = "lblPreco", Text = "Preço: R$ 0,00", AutoSize = true };
    private readonly Label lblEstoque = new() { Name = "lblEstoque", Text = "Estoque: 0", AutoSize = true };
    private readonly Button btnAdicionarItem = new() { Name = "btnAdicionarItem", Text = "Adicionar Item" };
    private readonly Button btnRemoverItem = new() { Name = "btnRemoverItem", Text = "Remover Item" };
    private readonly Button btnFinalizarVenda = new() { Name = "btnFinalizarVenda", Text = "Finalizar Venda" };
    private readonly DataGridView dgvItens = new() { Name = "dgvItens", ReadOnly = true, AutoGenerateColumns = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false };
    private readonly Label lblTotal = new() { Name = "lblTotal", Text = "Total: R$ 0,00", Font = new Font("Segoe UI", 10, FontStyle.Bold), AutoSize = false, TextAlign = ContentAlignment.MiddleLeft };

    private readonly List<ItemVenda> _itensVenda = new();

    public FrmVendas()
    {
        Text = "Registro de Vendas";
        Width = 920;
        Height = 580;
        StartPosition = FormStartPosition.CenterParent;
        AutoScaleMode = AutoScaleMode.Font;
        Padding = new Padding(12);

        InicializarLayout();
        AssociarEventos();
        CarregarCombos();
        AtualizarGrid();
    }

    private void InicializarLayout()
    {
        FormLayout.AnexarEmGrade(cmbCliente);
        FormLayout.AnexarEmGrade(cmbProduto);
        FormLayout.AnexarEmGrade(txtQuantidade);

        var pnlInfoProduto = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 4, 8, 4),
            Padding = new Padding(0),
            AutoSize = false
        };
        lblPreco.Margin = new Padding(0, 6, 24, 0);
        lblEstoque.Margin = new Padding(0, 6, 0, 0);
        pnlInfoProduto.Controls.Add(lblPreco);
        pnlInfoProduto.Controls.Add(lblEstoque);

        var pnlAcoesItens = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 6, 0, 6),
            Padding = new Padding(0)
        };
        foreach (var b in new[] { btnAdicionarItem, btnRemoverItem })
        {
            b.AutoSize = true;
            b.Margin = new Padding(0, 0, 8, 0);
            b.MinimumSize = new Size(120, 30);
            pnlAcoesItens.Controls.Add(b);
        }

        var pnlRodape = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            GrowStyle = TableLayoutPanelGrowStyle.FixedSize,
            Margin = new Padding(0, 8, 0, 0)
        };
        FormLayout.DefinirColunas(pnlRodape,
            new ColumnStyle(SizeType.Percent, 100f),
            new ColumnStyle(SizeType.AutoSize));
        FormLayout.DefinirLinhas(pnlRodape, new RowStyle(SizeType.Absolute, 44f));
        lblTotal.Dock = DockStyle.Fill;
        lblTotal.Margin = new Padding(0, 8, 12, 0);
        btnFinalizarVenda.AutoSize = true;
        btnFinalizarVenda.MinimumSize = new Size(150, 34);
        btnFinalizarVenda.Margin = new Padding(0, 4, 0, 0);
        pnlRodape.Controls.Add(lblTotal, 0, 0);
        pnlRodape.Controls.Add(btnFinalizarVenda, 1, 0);

        var grid = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            GrowStyle = TableLayoutPanelGrowStyle.FixedSize,
            Padding = new Padding(0)
        };
        FormLayout.AplicarColunasQuatroCampos(grid);
        FormLayout.DefinirLinhas(grid,
            new RowStyle(SizeType.Absolute, 40),
            new RowStyle(SizeType.Absolute, 40),
            new RowStyle(SizeType.Absolute, 42),
            new RowStyle(SizeType.Absolute, 44),
            new RowStyle(SizeType.Percent, 100f),
            new RowStyle(SizeType.Absolute, 48));

        grid.Controls.Add(FormLayout.CriarLabelCampo("Cliente"), 0, 0);
        grid.Controls.Add(cmbCliente, 1, 0);
        grid.SetColumnSpan(cmbCliente, 3);

        grid.Controls.Add(FormLayout.CriarLabelCampo("Produto"), 0, 1);
        grid.Controls.Add(cmbProduto, 1, 1);
        grid.Controls.Add(FormLayout.CriarLabelCampo("Quantidade"), 2, 1);
        grid.Controls.Add(txtQuantidade, 3, 1);

        grid.Controls.Add(pnlInfoProduto, 0, 2);
        grid.SetColumnSpan(pnlInfoProduto, 4);

        grid.Controls.Add(pnlAcoesItens, 0, 3);
        grid.SetColumnSpan(pnlAcoesItens, 4);

        grid.Controls.Add(dgvItens, 0, 4);
        grid.SetColumnSpan(dgvItens, 4);
        dgvItens.Dock = DockStyle.Fill;
        dgvItens.Margin = new Padding(0, 4, 0, 0);

        grid.Controls.Add(pnlRodape, 0, 5);
        grid.SetColumnSpan(pnlRodape, 4);

        Controls.Add(grid);
    }

    private void AssociarEventos()
    {
        cmbProduto.SelectedIndexChanged += (_, _) => AtualizarInfoProduto();
        btnAdicionarItem.Click += (_, _) => AdicionarItem();
        btnRemoverItem.Click += (_, _) => RemoverItem();
        btnFinalizarVenda.Click += (_, _) => FinalizarVenda();
    }

    private void CarregarCombos()
    {
        var clientes = _clienteService.Listar();
        cmbCliente.DataSource = clientes;
        cmbCliente.DisplayMember = nameof(Cliente.Nome);
        cmbCliente.ValueMember = nameof(Cliente.Id);

        var produtos = _produtoService.Listar();
        cmbProduto.DataSource = produtos;
        cmbProduto.DisplayMember = nameof(Produto.Nome);
        cmbProduto.ValueMember = nameof(Produto.Id);

        AtualizarInfoProduto();
    }

    private void AtualizarInfoProduto()
    {
        if (cmbProduto.SelectedItem is not Produto produto)
        {
            lblPreco.Text = "Preço: R$ 0,00";
            lblEstoque.Text = "Estoque: 0";
            return;
        }

        lblPreco.Text = $"Preço: {produto.Preco:C}";
        lblEstoque.Text = $"Estoque: {produto.Quantidade}";
    }

    private void AdicionarItem()
    {
        try
        {
            if (cmbProduto.SelectedItem is not Produto produto)
            {
                MessageBox.Show("Selecione um produto.");
                return;
            }

            if (!int.TryParse(txtQuantidade.Text, out var quantidade) || quantidade <= 0)
            {
                MessageBox.Show("Informe uma quantidade válida.");
                return;
            }

            var quantidadeJaAdicionada = _itensVenda.Where(i => i.ProdutoId == produto.Id).Sum(i => i.Quantidade);
            if (quantidade + quantidadeJaAdicionada > produto.Quantidade)
            {
                MessageBox.Show("Quantidade maior que o estoque disponível.");
                return;
            }

            _itensVenda.Add(new ItemVenda
            {
                ProdutoId = produto.Id,
                ProdutoNome = produto.Nome,
                Quantidade = quantidade,
                PrecoUnitario = produto.Preco,
                Subtotal = produto.Preco * quantidade
            });

            txtQuantidade.Clear();
            AtualizarGrid();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void RemoverItem()
    {
        if (dgvItens.CurrentRow?.DataBoundItem is ItemVenda item)
        {
            _itensVenda.Remove(item);
            AtualizarGrid();
        }
    }

    private void AtualizarGrid()
    {
        dgvItens.DataSource = null;
        dgvItens.DataSource = _itensVenda.Select(i => new ItemVenda
        {
            ProdutoId = i.ProdutoId,
            ProdutoNome = i.ProdutoNome,
            Quantidade = i.Quantidade,
            PrecoUnitario = i.PrecoUnitario,
            Subtotal = i.Subtotal
        }).ToList();

        lblTotal.Text = $"Total: {_itensVenda.Sum(i => i.Subtotal):C}";
    }

    private void FinalizarVenda()
    {
        try
        {
            if (cmbCliente.SelectedItem is not Cliente cliente)
            {
                MessageBox.Show("Selecione um cliente.");
                return;
            }

            var venda = new Venda
            {
                ClienteId = cliente.Id,
                DataVenda = DateTime.Now,
                ValorTotal = _itensVenda.Sum(i => i.Subtotal),
                Itens = _itensVenda.Select(i => new ItemVenda
                {
                    ProdutoId = i.ProdutoId,
                    Quantidade = i.Quantidade,
                    PrecoUnitario = i.PrecoUnitario,
                    Subtotal = i.Subtotal
                }).ToList()
            };

            _vendaService.RegistrarVenda(venda);
            MessageBox.Show("Venda registrada com sucesso.", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

            _itensVenda.Clear();
            AtualizarGrid();
            CarregarCombos();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
