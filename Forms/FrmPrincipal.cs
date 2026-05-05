namespace EstoqueFacil.Forms;

public class FrmPrincipal : Form
{
    public FrmPrincipal()
    {
        Text = "EstoqueFácil - Principal";
        Width = 500;
        Height = 350;
        StartPosition = FormStartPosition.CenterScreen;

        InicializarMenu();
    }

    private void InicializarMenu()
    {
        var panel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(20),
            FlowDirection = FlowDirection.TopDown,
            AutoScroll = true
        };

        panel.Controls.Add(CriarBotao("Produtos", (_, _) => new FrmProdutos().ShowDialog()));
        panel.Controls.Add(CriarBotao("Clientes", (_, _) => new FrmClientes().ShowDialog()));
        panel.Controls.Add(CriarBotao("Vendas", (_, _) => new FrmVendas().ShowDialog()));
        panel.Controls.Add(CriarBotao("Relatórios", (_, _) => new FrmRelatorios().ShowDialog()));
        panel.Controls.Add(CriarBotao("Sobre", (_, _) => new FrmSobre().ShowDialog()));
        panel.Controls.Add(CriarBotao("Sair", (_, _) => Close()));

        Controls.Add(panel);
    }

    private static Button CriarBotao(string texto, EventHandler evento)
    {
        var button = new Button
        {
            Text = texto,
            Width = 200,
            Height = 40,
            Margin = new Padding(6)
        };
        button.Click += evento;
        return button;
    }
}
