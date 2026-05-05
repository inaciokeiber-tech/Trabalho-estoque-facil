using System.Drawing;

namespace EstoqueFacil.Forms;

/// <summary>
/// Helpers para TableLayoutPanel. Evita duplicar <see cref="TableLayoutPanel.ColumnStyles"/> /
/// <see cref="TableLayoutPanel.RowStyles"/>: ao definir <c>ColumnCount</c>/<c>RowCount</c>, o WinForms
/// já cria uma entrada por coluna/linha; chamar <c>Add()</c> de novo dobra o tamanho lógico da grade e,
/// com <see cref="TableLayoutPanelGrowStyle.FixedSize"/>, gera
/// <see cref="ArgumentException"/>: "Não é possível criar Colunas ou Linhas adicionais...".
/// </summary>
internal static class FormLayout
{
    public static Label CriarLabelCampo(string texto) => new()
    {
        Text = texto,
        TextAlign = ContentAlignment.MiddleRight,
        AutoSize = false,
        Dock = DockStyle.Fill,
        Margin = new Padding(0, 0, 10, 0)
    };

    public static void AnexarEmGrade(Control controle, Padding? margem = null)
    {
        controle.Dock = DockStyle.Fill;
        controle.Margin = margem ?? new Padding(0, 4, 8, 4);
    }

    public static void AplicarColunasQuatroCampos(TableLayoutPanel grid, int larguraRotulo = 110) =>
        DefinirColunas(grid,
            new ColumnStyle(SizeType.Absolute, larguraRotulo),
            new ColumnStyle(SizeType.Percent, 50f),
            new ColumnStyle(SizeType.Absolute, larguraRotulo),
            new ColumnStyle(SizeType.Percent, 50f));

    public static void DefinirColunas(TableLayoutPanel grid, params ColumnStyle[] styles)
    {
        if (grid == null)
            throw new ArgumentNullException(nameof(grid));

        grid.ColumnStyles.Clear();
        grid.ColumnCount = styles.Length;

        foreach (var style in styles)
            grid.ColumnStyles.Add(style);
    }

    public static void DefinirLinhas(TableLayoutPanel grid, params RowStyle[] styles)
    {
        if (grid == null)
            throw new ArgumentNullException(nameof(grid));

        grid.RowStyles.Clear();
        grid.RowCount = styles.Length;

        foreach (var style in styles)
            grid.RowStyles.Add(style);
    }

    /// <summary>
    /// Próxima linha após inserir [rótulo | campo (colspan)]. Útil quando a quantidade de linhas é dinâmica.
    /// </summary>
    public static int AdicionarLinhaRotuloCampo(
        TableLayoutPanel grid,
        int linha,
        string textoRotulo,
        Control campo,
        int colunaRotulo,
        int colunaCampo,
        int colspanCampo)
    {
        grid.Controls.Add(CriarLabelCampo(textoRotulo), colunaRotulo, linha);
        grid.Controls.Add(campo, colunaCampo, linha);
        if (colspanCampo > 1)
            grid.SetColumnSpan(campo, colspanCampo);
        return linha + 1;
    }
}
