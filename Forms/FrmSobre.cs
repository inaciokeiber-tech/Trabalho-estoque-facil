namespace EstoqueFacil.Forms;

public class FrmSobre : Form
{
    public FrmSobre()
    {
        Text = "Sobre o Sistema";
        Width = 420;
        Height = 260;
        StartPosition = FormStartPosition.CenterParent;

        var lblInfo = new Label
        {
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 10),
            Text = "EstoqueFácil\n\nLinguagem: C#\nPlataforma: .NET 8\nBanco: SQLite\nFinalidade: Projeto didático UC12"
        };

        Controls.Add(lblInfo);
    }
}
