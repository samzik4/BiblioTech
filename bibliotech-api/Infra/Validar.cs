using System.Net.Mail;
using System.Text.RegularExpressions;

namespace BiblioTech.Api.Infra;

public static partial class Validar
{
    public static string Obrigatorio(string? valor, string campo, int max = 255)
    {
        var texto = valor?.Trim();
        if (string.IsNullOrEmpty(texto)) throw new RegraException($"{campo} é obrigatório.");
        if (texto.Length > max) throw new RegraException($"{campo} deve ter no máximo {max} caracteres.");
        return texto;
    }

    public static string? Opcional(string? valor, string campo, int max = 255)
    {
        var texto = valor?.Trim();
        if (string.IsNullOrEmpty(texto)) return null;
        if (texto.Length > max) throw new RegraException($"{campo} deve ter no máximo {max} caracteres.");
        return texto;
    }

    public static string Email(string? valor, string campo = "E-mail")
    {
        var email = Obrigatorio(valor, campo, 150).ToLowerInvariant();
        if (!MailAddress.TryCreate(email, out _)) throw new RegraException($"{campo} inválido.");
        return email;
    }

    public static string? EmailOpcional(string? valor)
    {
        return string.IsNullOrWhiteSpace(valor) ? null : Email(valor);
    }

    public static string Telefone(string? valor, string campo = "Telefone")
    {
        var digitos = Digitos(Obrigatorio(valor, campo, 20));
        if (digitos.Length is < 10 or > 11) throw new RegraException($"{campo} inválido.");
        return digitos;
    }

    public static string? TelefoneOpcional(string? valor)
    {
        return string.IsNullOrWhiteSpace(valor) ? null : Telefone(valor);
    }

    public static string Digitos(string? valor) => SoDigitos().Replace(valor ?? "", "");

    public static string Cpf(string? valor)
    {
        var cpf = Digitos(valor);
        if (!CpfValido(cpf)) throw new RegraException("CPF inválido.");
        return cpf;
    }

    public static string Documento(string? tipoPessoa, string? valor)
    {
        var doc = Digitos(valor);
        return tipoPessoa switch
        {
            "PF" => CpfValido(doc) ? doc : throw new RegraException("CPF inválido."),
            "PJ" => CnpjValido(doc) ? doc : throw new RegraException("CNPJ inválido."),
            _ => throw new RegraException("Tipo de pessoa deve ser PF ou PJ.")
        };
    }

    private static bool CpfValido(string cpf)
    {
        if (cpf.Length != 11 || cpf.Distinct().Count() == 1) return false;
        var numeros = cpf.Select(c => c - '0').ToArray();
        for (var t = 9; t < 11; t++)
        {
            var soma = 0;
            for (var i = 0; i < t; i++) soma += numeros[i] * (t + 1 - i);
            var digito = soma * 10 % 11 % 10;
            if (numeros[t] != digito) return false;
        }
        return true;
    }

    private static bool CnpjValido(string cnpj)
    {
        if (cnpj.Length != 14 || cnpj.Distinct().Count() == 1) return false;
        var numeros = cnpj.Select(c => c - '0').ToArray();
        int[] p1 = [5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];
        int[] p2 = [6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];
        return numeros[12] == Digito(numeros, p1) && numeros[13] == Digito(numeros, p2);
    }

    private static int Digito(int[] numeros, int[] pesos)
    {
        var soma = pesos.Select((p, i) => p * numeros[i]).Sum();
        var resto = soma % 11;
        return resto < 2 ? 0 : 11 - resto;
    }

    [GeneratedRegex("[^0-9]")]
    private static partial Regex SoDigitos();
}
