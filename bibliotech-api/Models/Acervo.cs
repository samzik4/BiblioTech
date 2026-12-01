using System.ComponentModel.DataAnnotations.Schema;

namespace BiblioTech.Api.Models;

[Table("Genero")]
public class Genero
{
    [Column("id_gen")] public int Id { get; set; }
    [Column("nome_gen")] public string Nome { get; set; } = "";
    public List<Livro> Livros { get; set; } = [];
}

[Table("Livro")]
public class Livro
{
    [Column("id_liv")] public int Id { get; set; }
    [Column("titulo_liv")] public string Titulo { get; set; } = "";
    [Column("autor_liv")] public string Autor { get; set; } = "";
    [Column("editora_liv")] public string Editora { get; set; } = "";
    [Column("sinopse_liv")] public string? Sinopse { get; set; }
    [Column("ano_publicacao_liv")] public short AnoPublicacao { get; set; }
    [Column("isbn_liv")] public string Isbn { get; set; } = "";
    [Column("data_cadastro_liv")] public DateTime DataCadastro { get; set; }
    [Column("id_gen_fk")] public int GeneroId { get; set; }
    public Genero? Genero { get; set; }
    public List<Exemplar> Exemplares { get; set; } = [];
    public List<ItemAquisicao> ItensAquisicao { get; set; } = [];
}

[Table("Localizacao")]
public class Localizacao
{
    [Column("id_loc")] public int Id { get; set; }
    [Column("setor_loc")] public string Setor { get; set; } = "";
    [Column("numero_estante_loc")] public int Estante { get; set; }
    [Column("numero_prateleira_loc")] public int Prateleira { get; set; }
    public List<Exemplar> Exemplares { get; set; } = [];
}

[Table("StatusExemplar")]
public class StatusExemplar
{
    public const byte Disponivel = 1;
    public const byte Emprestado = 2;
    public const byte Perdido = 3;
    public const byte Danificado = 4;
    public const byte Descartado = 5;

    [Column("id_sta_exe")] public byte Id { get; set; }
    [Column("nome_sta_exe")] public string Nome { get; set; } = "";
}

[Table("Exemplar")]
public class Exemplar
{
    [Column("id_exe")] public int Id { get; set; }
    [Column("codigo_exe")] public string Codigo { get; set; } = "";
    [Column("data_cadastro_exe")] public DateTime DataCadastro { get; set; }
    [Column("id_liv_fk")] public int LivroId { get; set; }
    [Column("id_loc_fk")] public int LocalizacaoId { get; set; }
    [Column("id_sta_exe_fk")] public byte StatusId { get; set; } = StatusExemplar.Disponivel;
    [Column("id_item_aqui_fk")] public int? ItemAquisicaoId { get; set; }
    public Livro? Livro { get; set; }
    public Localizacao? Localizacao { get; set; }
    public StatusExemplar? Status { get; set; }
    public ItemAquisicao? ItemAquisicao { get; set; }
    public List<HistoricoStatusExemplar> Historico { get; set; } = [];
    public List<Emprestimo> Emprestimos { get; set; } = [];
}

[Table("HistoricoStatusExemplar")]
public class HistoricoStatusExemplar
{
    [Column("id_his_sta_exe")] public int Id { get; set; }
    [Column("data_alteracao_his")] public DateTime DataAlteracao { get; set; }
    [Column("descricao_his")] public string? Descricao { get; set; }
    [Column("id_exe_fk")] public int ExemplarId { get; set; }
    [Column("id_sta_exe_fk")] public byte StatusId { get; set; }
    [Column("id_fun_fk")] public int FuncionarioId { get; set; }
    public Exemplar? Exemplar { get; set; }
    public StatusExemplar? Status { get; set; }
    public Funcionario? Funcionario { get; set; }
}
