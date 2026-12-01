using System.ComponentModel.DataAnnotations.Schema;

namespace BiblioTech.Api.Models;

[Table("Aquisicao")]
public class Aquisicao
{
    public const string Compra = "Compra";
    public const string Doacao = "Doacao";

    [Column("id_aqui")] public int Id { get; set; }
    [Column("tipo_aqui")] public string Tipo { get; set; } = "";
    [Column("data_aqui")] public DateOnly Data { get; set; }
    [Column("modalidade_compra_aqui")] public string? ModalidadeCompra { get; set; }
    [Column("numero_processo_aqui")] public string? NumeroProcesso { get; set; }
    [Column("valor_aqui")] public decimal? Valor { get; set; }
    [Column("observacao_aqui")] public string? Observacao { get; set; }
    [Column("id_forn_fk")] public int? FornecedorId { get; set; }
    [Column("id_doa_fk")] public int? DoadorId { get; set; }
    [Column("id_fun_fk")] public int FuncionarioId { get; set; }
    public Fornecedor? Fornecedor { get; set; }
    public Doador? Doador { get; set; }
    public Funcionario? Funcionario { get; set; }
    public List<ItemAquisicao> Itens { get; set; } = [];
}

[Table("ItemAquisicao")]
public class ItemAquisicao
{
    [Column("id_item_aqui")] public int Id { get; set; }
    [Column("quantidade_item_aqui")] public int Quantidade { get; set; }
    [Column("id_aqui_fk")] public int AquisicaoId { get; set; }
    [Column("id_liv_fk")] public int LivroId { get; set; }
    public Aquisicao? Aquisicao { get; set; }
    public Livro? Livro { get; set; }
    public List<Exemplar> Exemplares { get; set; } = [];
}
