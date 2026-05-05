using System.Drawing;
using EstoqueFacil.Models;
using EstoqueFacil.Services;

namespace EstoqueFacil.Forms;

public class FrmProdutos : Form
{
    private readonly ProdutoService _service = new();

    private readonly TextBox txtId = new()
    {
        Name = "txtId",
        ReadOnly = true,
        BackColor = SystemColors.Control,
        BorderStyle = BorderStyle.FixedSingle
    };
    private readonly TextBox txtNome = new() { Name = "txtNome" };
    private readonly TextBox txtCategoria = new() { Name = "txtCategoria" };
    private readonly TextBox txtPreco = new() { Name = "txtPreco" };
    private readonly TextBox txtQuantidade = new() { Name = "txtQuantidade" };
    private readonly TextBox txtPesquisa = new() { Name = "txtPesquisa" };

    private readonly Button btnNovo = new() { Name = "btnNovo", Text = "Novo" };
    private readonly Button btnSalvar = new() { Name = "btnSalvar", Text = "Salvar" };
    private readonly Button btnExcluir = new() { Name = "btnExcluir", Text = "Excluir" };
    private readonly Button btnPesquisar = new() { Name = "btnPesquisar", Text = "Pesquisar" };
    private readonly Button btnAtualizarLista = new() { Name = "btnAtualizarLista", Text = "Atualizar Lista" };

    private readonly DataGridView dgvProdutos = new() { Name = "dgvProdutos", ReadOnly = true, AutoGenerateColumns = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false };

    public FrmProdutos()
    {
        Text = "Cadastro de Produtos";
        Width = 900;
        Height = 560;
        StartPosition = FormStartPosition.CenterParent;
        AutoScaleMode = AutoScaleMode.Font;
        Padding = new Padding(12);

        InicializarLayout();
        AssociarEventos();
        CarregarLista();
    }

    private void InicializarLayout()
    {
        var lblId = FormLayout.CriarLabelCampo("Id");
        var lblNome = FormLayout.CriarLabelCampo("Nome");
        var lblCategoria = FormLayout.CriarLabelCampo("Categoria");
        var lblPreco = FormLayout.CriarLabelCampo("Preço");
        var lblQuantidade = FormLayout.CriarLabelCampo("Quantidade");
        var lblPesquisa = FormLayout.CriarLabelCampo("Pesquisa");

        foreach (var tb in new[] { txtNome, txtCategoria, txtPreco, txtQuantidade, txtPesquisa })
            FormLayout.AnexarEmGrade(tb);

        txtId.AutoSize = false;
        txtId.Size = new Size(120, txtId.PreferredHeight);
        txtId.Margin = new Padding(0, 4, 8, 4);

        var pnlId = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            Padding = new Padding(0)
        };
        pnlId.Controls.Add(txtId);

        var pnlBotoes = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            AutoSize = true,
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 6, 0, 6),
            Padding = new Padding(0)
        };
        foreach (var b in new[] { btnNovo, btnSalvar, btnExcluir })
        {
            b.AutoSize = true;
            b.Margin = new Padding(0, 0, 8, 0);
            b.MinimumSize = new Size(88, 28);
            pnlBotoes.Controls.Add(b);
        }

        var pnlPesquisaBotoes = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            AutoSize = true,
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 2, 0, 2),
            Padding = new Padding(0)
        };
        btnPesquisar.AutoSize = true;
        btnAtualizarLista.AutoSize = true;
        btnPesquisar.Margin = new Padding(0, 0, 8, 0);
        pnlPesquisaBotoes.Controls.Add(btnPesquisar);
        pnlPesquisaBotoes.Controls.Add(btnAtualizarLista);

        var grid = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            GrowStyle = TableLayoutPanelGrowStyle.FixedSize,
            Padding = new Padding(0)
        };
        FormLayout.AplicarColunasQuatroCampos(grid);
        FormLayout.DefinirLinhas(grid,
            new RowStyle(SizeType.Absolute, 38),
            new RowStyle(SizeType.Absolute, 38),
            new RowStyle(SizeType.Absolute, 38),
            new RowStyle(SizeType.Absolute, 42),
            new RowStyle(SizeType.Absolute, 40),
            new RowStyle(SizeType.Percent, 100f));

        grid.Controls.Add(lblId, 0, 0);
        grid.Controls.Add(pnlId, 1, 0);
        grid.SetColumnSpan(pnlId, 3);

        grid.Controls.Add(lblNome, 0, 1);
        grid.Controls.Add(txtNome, 1, 1);
        grid.Controls.Add(lblCategoria, 2, 1);
        grid.Controls.Add(txtCategoria, 3, 1);

        grid.Controls.Add(lblPreco, 0, 2);
        grid.Controls.Add(txtPreco, 1, 2);
        grid.Controls.Add(lblQuantidade, 2, 2);
        grid.Controls.Add(txtQuantidade, 3, 2);

        grid.Controls.Add(pnlBotoes, 0, 3);
        grid.SetColumnSpan(pnlBotoes, 4);

        grid.Controls.Add(lblPesquisa, 0, 4);
        grid.Controls.Add(txtPesquisa, 1, 4);
        grid.SetColumnSpan(txtPesquisa, 2);
        grid.Controls.Add(pnlPesquisaBotoes, 3, 4);

        grid.Controls.Add(dgvProdutos, 0, 5);
        grid.SetColumnSpan(dgvProdutos, 4);
        dgvProdutos.Dock = DockStyle.Fill;
        dgvProdutos.Margin = new Padding(0, 8, 0, 0);

        Controls.Add(grid);
    }

    private void AssociarEventos()
    {
        btnNovo.Click += (_, _) => LimparCampos();
        btnSalvar.Click += (_, _) => Salvar();
        btnExcluir.Click += (_, _) => Excluir();
        btnPesquisar.Click += (_, _) => Pesquisar();
        btnAtualizarLista.Click += (_, _) => CarregarLista();
        dgvProdutos.CellClick += (_, e) => PreencherCamposPorLinha(e.RowIndex);
    }

    private void Salvar()
    {
        try
        {
            var produto = new Produto
            {
                Id = int.TryParse(txtId.Text, out var id) ? id : 0,
                Nome = txtNome.Text.Trim(),
                Categoria = txtCategoria.Text.Trim(),
                Preco = decimal.TryParse(txtPreco.Text, out var preco) ? preco : 0,
                Quantidade = int.TryParse(txtQuantidade.Text, out var quantidade) ? quantidade : -1
            };

            _service.Salvar(produto);
            MessageBox.Show("Produto salvo com sucesso.", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LimparCampos();
            CarregarLista();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void Excluir()
    {
        try
        {
            if (!int.TryParse(txtId.Text, out var id) || id <= 0)
            {
                MessageBox.Show("Selecione um produto para excluir.");
                return;
            }

            var confirmacao = MessageBox.Show("Deseja realmente excluir o produto?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmacao != DialogResult.Yes) return;

            _service.Excluir(id);
            MessageBox.Show("Produto excluído.");
            LimparCampos();
            CarregarLista();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void Pesquisar()
    {
        try
        {
            dgvProdutos.DataSource = _service.PesquisarPorNome(txtPesquisa.Text.Trim());
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void CarregarLista()
    {
        dgvProdutos.DataSource = _service.Listar();
    }

    private void PreencherCamposPorLinha(int rowIndex)
    {
        if (rowIndex < 0) return;
        var row = dgvProdutos.Rows[rowIndex];
        txtId.Text = row.Cells[nameof(Produto.Id)].Value?.ToString();
        txtNome.Text = row.Cells[nameof(Produto.Nome)].Value?.ToString();
        txtCategoria.Text = row.Cells[nameof(Produto.Categoria)].Value?.ToString();
        txtPreco.Text = row.Cells[nameof(Produto.Preco)].Value?.ToString();
        txtQuantidade.Text = row.Cells[nameof(Produto.Quantidade)].Value?.ToString();
    }

    private void LimparCampos()
    {
        txtId.Clear(); txtNome.Clear(); txtCategoria.Clear(); txtPreco.Clear(); txtQuantidade.Clear();
        txtNome.Focus();
    }
}
