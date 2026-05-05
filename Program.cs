using EstoqueFacil.Data;
using EstoqueFacil.Forms;

namespace EstoqueFacil;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Inicializa o banco local (SQLite) antes de abrir as telas.
        Database.CriarBanco();

        Application.Run(new FrmLogin());
    }
}
