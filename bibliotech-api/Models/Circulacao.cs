using System.ComponentModel.DataAnnotations.Schema;

namespace BiblioTech.Api.Models;

[Table("Emprestimo")]
public class Emprestimo
{
    public const string Ativo = "Ativo";
    public const string Devolvido = "Devolvido";
    public const string Vencido = "Vencido";

    [Column("id_emp")] public int Id { get; set; }
    [Column("data_emp")] public DateOnly DataEmprestimo { get; set; }
    [Column("data_prevista_devolucao_emp")] public DateOnly DataPrevista { get; set; }
    [Column("data_devolucao_emp")] public DateOnly? DataDevolucao { get; set; }
    [Column("status_emp")] public string Status { get; set; } = Ativo;
    [Column("id_usu_fk")] public int UsuarioId { get; set; }
    [Column("id_exe_fk")] public int ExemplarId { get; set; }
    [Column("id_fun_fk")] public int FuncionarioId { get; set; }
    public Usuario? Usuario { get; set; }
    public Exemplar? Exemplar { get; set; }
    public Funcionario? Funcionario { get; set; }
    public Penalidade? Penalidade { get; set; }
}

[Table("Penalidade")]
public class Penalidade
{
    [Column("id_pen")] public int Id { get; set; }
    [Column("dias_atraso_pen")] public int DiasAtraso { get; set; }
    [Column("dias_penalidade_pen")] public int DiasPenalidade { get; set; }
    [Column("data_inicio_pen")] public DateOnly DataInicio { get; set; }
    [Column("data_fim_pen")] public DateOnly DataFim { get; set; }
    [Column("id_emp_fk")] public int EmprestimoId { get; set; }
    public Emprestimo? Emprestimo { get; set; }
}
