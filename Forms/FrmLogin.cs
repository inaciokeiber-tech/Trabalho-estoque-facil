using System.Drawing;

namespace EstoqueFacil.Forms;

public class FrmLogin : Form
{
    private readonly TextBox txtUsuario = new() { Name = "txtUsuario" };
    private readonly TextBox txtSenha = new() { Name = "txtSenha", PasswordChar = '*' };
    private readonly Button btnEntrar = new() { Name = "btnEntrar", Text = "Entrar" };
    private readonly Button btnSair = new() { Name = "btnSair", Text = "Sair" };

    public FrmLogin()
    {
        Text = "EstoqueFácil - Login";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Width = 380;
        Height = 220;
        AutoScaleMode = AutoScaleMode.Font;
        Padding = new Padding(16);

        InicializarControles();
        AssociarEventos();
    }

    private void InicializarControles()
    {
        FormLayout.AnexarEmGrade(txtUsuario);
        FormLayout.AnexarEmGrade(txtSenha);
        txtUsuario.Text = "admin";
        txtSenha.Text = "admin";

        var pnlBotoes = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 12, 0, 0),
            Padding = new Padding(0)
        };
        btnEntrar.MinimumSize = new Size(100, 32);
        btnSair.MinimumSize = new Size(100, 32);
        btnEntrar.Margin = new Padding(0, 0, 8, 0);
        pnlBotoes.Controls.Add(btnEntrar);
        pnlBotoes.Controls.Add(btnSair);

        var grid = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            GrowStyle = TableLayoutPanelGrowStyle.FixedSize,
            Padding = new Padding(0)
        };
        FormLayout.DefinirColunas(grid,
            new ColumnStyle(SizeType.Absolute, 96),
            new ColumnStyle(SizeType.Percent, 100f));
        FormLayout.DefinirLinhas(grid,
            new RowStyle(SizeType.Absolute, 40),
            new RowStyle(SizeType.Absolute, 40),
            new RowStyle(SizeType.Absolute, 48));

        grid.Controls.Add(FormLayout.CriarLabelCampo("Usuário"), 0, 0);
        grid.Controls.Add(txtUsuario, 1, 0);
        grid.Controls.Add(FormLayout.CriarLabelCampo("Senha"), 0, 1);
        grid.Controls.Add(txtSenha, 1, 1);
        grid.Controls.Add(pnlBotoes, 1, 2);

        Controls.Add(grid);
    }

    private void AssociarEventos()
    {
        btnEntrar.Click += (_, _) => Entrar();
        btnSair.Click += (_, _) => Close();
    }

    private void Entrar()
    {
        if (txtUsuario.Text == "admin" && txtSenha.Text == "admin")
        {
            Hide();
            using var frmPrincipal = new FrmPrincipal();
            frmPrincipal.ShowDialog();
            Close();
            return;
        }

        MessageBox.Show("Usuário ou senha inválidos.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
