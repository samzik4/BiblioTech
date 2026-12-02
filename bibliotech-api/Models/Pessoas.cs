using System.ComponentModel.DataAnnotations.Schema;

namespace BiblioTech.Api.Models;

[Table("Funcionario")]
public class Funcionario
{
    [Column("id_fun")] public int Id { get; set; }
    [Column("nome_fun")] public string Nome { get; set; } = "";
    [Column("cpf_fun")] public string Cpf { get; set; } = "";
    [Column("data_admissao_fun")] public DateOnly DataAdmissao { get; set; }
    [Column("telefone_fun")] public string Telefone { get; set; } = "";
    [Column("email_fun")] public string Email { get; set; } = "";
    [Column("senha_hash_fun")] public string SenhaHash { get; set; } = "";
    [Column("token_reset_fun")] public string? TokenReset { get; set; }
    [Column("token_reset_expira_fun")] public DateTime? TokenResetExpira { get; set; }
    [Column("ativo_fun")] public bool Ativo { get; set; } = true;
}

[Table("Usuario")]
public class Usuario
{
    [Column("id_usu")] public int Id { get; set; }
    [Column("nome_usu")] public string Nome { get; set; } = "";
    [Column("email_usu")] public string Email { get; set; } = "";
    [Column("matricula_usu")] public string Matricula { get; set; } = "";
    [Column("telefone_usu")] public string Telefone { get; set; } = "";
    [Column("data_cadastro_usu")] public DateTime DataCadastro { get; set; }
    public List<Emprestimo> Emprestimos { get; set; } = [];
    public Doador? Doador { get; set; }
}

[Table("Fornecedor")]
public class Fornecedor
{
    [Column("id_forn")] public int Id { get; set; }
    [Column("tipo_pessoa_forn")] public string TipoPessoa { get; set; } = "";
    [Column("cpf_cnpj_forn")] public string CpfCnpj { get; set; } = "";
    [Column("nome_forn")] public string Nome { get; set; } = "";
    [Column("telefone_forn")] public string Telefone { get; set; } = "";
    [Column("email_forn")] public string Email { get; set; } = "";
    public List<Aquisicao> Aquisicoes { get; set; } = [];
}

[Table("Doador")]
public class Doador
{
    [Column("id_doa")] public int Id { get; set; }
    [Column("tipo_pessoa_doa")] public string TipoPessoa { get; set; } = "";
    [Column("cpf_cnpj_doa")] public string CpfCnpj { get; set; } = "";
    [Column("nome_doa")] public string Nome { get; set; } = "";
    [Column("telefone_doa")] public string? Telefone { get; set; }
    [Column("email_doa")] public string? Email { get; set; }
    [Column("id_usu_fk")] public int? UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }
    public List<Aquisicao> Aquisicoes { get; set; } = [];
}
