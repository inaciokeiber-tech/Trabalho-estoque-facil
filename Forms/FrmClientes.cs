using System.Drawing;
using EstoqueFacil.Models;
using EstoqueFacil.Services;

namespace EstoqueFacil.Forms;

public class FrmClientes : Form
{
    private readonly ClienteService _service = new();

    private readonly TextBox txtId = new()
    {
        Name = "txtId",
        ReadOnly = true,
        BackColor = SystemColors.Control,
        BorderStyle = BorderStyle.FixedSingle
    };
    private readonly TextBox txtNome = new() { Name = "txtNome" };
    private readonly TextBox txtTelefone = new() { Name = "txtTelefone" };
    private readonly TextBox txtEmail = new() { Name = "txtEmail" };
    private readonly TextBox txtPesquisa = new() { Name = "txtPesquisa" };

    private readonly Button btnNovo = new() { Name = "btnNovo", Text = "Novo" };
    private readonly Button btnSalvar = new() { Name = "btnSalvar", Text = "Salvar" };
    private readonly Button btnExcluir = new() { Name = "btnExcluir", Text = "Excluir" };
    private readonly Button btnPesquisar = new() { Name = "btnPesquisar", Text = "Pesquisar" };
    private readonly Button btnAtualizarLista = new() { Name = "btnAtualizarLista", Text = "Atualizar Lista" };

    private readonly DataGridView dgvClientes = new() { Name = "dgvClientes", ReadOnly = true, AutoGenerateColumns = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false };

    public FrmClientes()
    {
        Text = "Cadastro de Clientes";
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
        var lblTelefone = FormLayout.CriarLabelCampo("Telefone");
        var lblEmail = FormLayout.CriarLabelCampo("E-mail");
        var lblPesquisa = FormLayout.CriarLabelCampo("Pesquisa");

        foreach (var tb in new[] { txtNome, txtTelefone, txtEmail, txtPesquisa })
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
        grid.Controls.Add(lblTelefone, 2, 1);
        grid.Controls.Add(txtTelefone, 3, 1);

        grid.Controls.Add(lblEmail, 0, 2);
        grid.Controls.Add(txtEmail, 1, 2);
        grid.SetColumnSpan(txtEmail, 3);

        grid.Controls.Add(pnlBotoes, 0, 3);
        grid.SetColumnSpan(pnlBotoes, 4);

        grid.Controls.Add(lblPesquisa, 0, 4);
        grid.Controls.Add(txtPesquisa, 1, 4);
        grid.SetColumnSpan(txtPesquisa, 2);
        grid.Controls.Add(pnlPesquisaBotoes, 3, 4);

        grid.Controls.Add(dgvClientes, 0, 5);
        grid.SetColumnSpan(dgvClientes, 4);
        dgvClientes.Dock = DockStyle.Fill;
        dgvClientes.Margin = new Padding(0, 8, 0, 0);

        Controls.Add(grid);
    }

    private void AssociarEventos()
    {
        btnNovo.Click += (_, _) => LimparCampos();
        btnSalvar.Click += (_, _) => Salvar();
        btnExcluir.Click += (_, _) => Excluir();
        btnPesquisar.Click += (_, _) => Pesquisar();
        btnAtualizarLista.Click += (_, _) => CarregarLista();
        dgvClientes.CellClick += (_, e) => PreencherCamposPorLinha(e.RowIndex);
    }

    private void Salvar()
    {
        try
        {
            var cliente = new Cliente
            {
                Id = int.TryParse(txtId.Text, out var id) ? id : 0,
                Nome = txtNome.Text.Trim(),
                Telefone = txtTelefone.Text.Trim(),
                Email = txtEmail.Text.Trim()
            };

            _service.Salvar(cliente);
            MessageBox.Show("Cliente salvo com sucesso.", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("Selecione um cliente para excluir.");
                return;
            }

            var confirmacao = MessageBox.Show(
                "Deseja realmente excluir o cliente?",
                "Confirmação",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (confirmacao != DialogResult.Yes) return;

            _service.Excluir(id);
            MessageBox.Show("Cliente excluído.");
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
            dgvClientes.DataSource = _service.PesquisarPorNome(txtPesquisa.Text.Trim());
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void CarregarLista()
    {
        dgvClientes.DataSource = _service.Listar();
    }

    private void PreencherCamposPorLinha(int rowIndex)
    {
        if (rowIndex < 0) return;
        var row = dgvClientes.Rows[rowIndex];
        txtId.Text = row.Cells[nameof(Cliente.Id)].Value?.ToString();
        txtNome.Text = row.Cells[nameof(Cliente.Nome)].Value?.ToString();
        txtTelefone.Text = row.Cells[nameof(Cliente.Telefone)].Value?.ToString();
        txtEmail.Text = row.Cells[nameof(Cliente.Email)].Value?.ToString();
    }

    private void LimparCampos()
    {
        txtId.Clear(); txtNome.Clear(); txtTelefone.Clear(); txtEmail.Clear();
        txtNome.Focus();
    }
}
