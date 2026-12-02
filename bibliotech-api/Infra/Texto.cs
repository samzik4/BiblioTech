namespace BiblioTech.Api.Infra;

public static class Texto
{
    /// <summary>Quantidade com singular/plural: Qtd(1, "livro", "livros") → "1 livro".</summary>
    public static string Qtd(int n, string singular, string plural) => $"{n} {(n == 1 ? singular : plural)}";
}
