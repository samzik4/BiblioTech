using BiblioTech.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BiblioTech.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Funcionario> Funcionarios => Set<Funcionario>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Fornecedor> Fornecedores => Set<Fornecedor>();
    public DbSet<Doador> Doadores => Set<Doador>();
    public DbSet<Genero> Generos => Set<Genero>();
    public DbSet<Livro> Livros => Set<Livro>();
    public DbSet<Localizacao> Localizacoes => Set<Localizacao>();
    public DbSet<StatusExemplar> StatusExemplares => Set<StatusExemplar>();
    public DbSet<Exemplar> Exemplares => Set<Exemplar>();
    public DbSet<HistoricoStatusExemplar> Historicos => Set<HistoricoStatusExemplar>();
    public DbSet<Aquisicao> Aquisicoes => Set<Aquisicao>();
    public DbSet<ItemAquisicao> ItensAquisicao => Set<ItemAquisicao>();
    public DbSet<Emprestimo> Emprestimos => Set<Emprestimo>();
    public DbSet<Penalidade> Penalidades => Set<Penalidade>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<StatusExemplar>().Property(s => s.Id).ValueGeneratedNever();

        b.Entity<Usuario>().Property(u => u.DataCadastro).ValueGeneratedOnAdd();
        b.Entity<Livro>().Property(l => l.DataCadastro).ValueGeneratedOnAdd();
        b.Entity<Exemplar>().Property(e => e.DataCadastro).ValueGeneratedOnAdd();
        b.Entity<HistoricoStatusExemplar>().Property(h => h.DataAlteracao).ValueGeneratedOnAdd();
        b.Entity<Penalidade>().Property(p => p.DiasPenalidade).ValueGeneratedOnAddOrUpdate();

        b.Entity<Doador>().HasOne(d => d.Usuario).WithOne(u => u.Doador).HasForeignKey<Doador>(d => d.UsuarioId);

        b.Entity<Livro>().HasOne(l => l.Genero).WithMany(g => g.Livros).HasForeignKey(l => l.GeneroId);

        b.Entity<Aquisicao>().HasOne(a => a.Fornecedor).WithMany(f => f.Aquisicoes).HasForeignKey(a => a.FornecedorId);
        b.Entity<Aquisicao>().HasOne(a => a.Doador).WithMany(d => d.Aquisicoes).HasForeignKey(a => a.DoadorId);
        b.Entity<Aquisicao>().HasOne(a => a.Funcionario).WithMany().HasForeignKey(a => a.FuncionarioId);
        b.Entity<ItemAquisicao>().HasOne(i => i.Aquisicao).WithMany(a => a.Itens).HasForeignKey(i => i.AquisicaoId);
        b.Entity<ItemAquisicao>().HasOne(i => i.Livro).WithMany(l => l.ItensAquisicao).HasForeignKey(i => i.LivroId);

        b.Entity<Exemplar>().HasOne(e => e.Livro).WithMany(l => l.Exemplares).HasForeignKey(e => e.LivroId);
        b.Entity<Exemplar>().HasOne(e => e.Localizacao).WithMany(l => l.Exemplares).HasForeignKey(e => e.LocalizacaoId);
        b.Entity<Exemplar>().HasOne(e => e.Status).WithMany().HasForeignKey(e => e.StatusId);
        b.Entity<Exemplar>().HasOne(e => e.ItemAquisicao).WithMany(i => i.Exemplares).HasForeignKey(e => e.ItemAquisicaoId);

        b.Entity<HistoricoStatusExemplar>().HasOne(h => h.Exemplar).WithMany(e => e.Historico).HasForeignKey(h => h.ExemplarId);
        b.Entity<HistoricoStatusExemplar>().HasOne(h => h.Status).WithMany().HasForeignKey(h => h.StatusId);
        b.Entity<HistoricoStatusExemplar>().HasOne(h => h.Funcionario).WithMany().HasForeignKey(h => h.FuncionarioId);

        b.Entity<Emprestimo>().HasOne(e => e.Usuario).WithMany(u => u.Emprestimos).HasForeignKey(e => e.UsuarioId);
        b.Entity<Emprestimo>().HasOne(e => e.Exemplar).WithMany(x => x.Emprestimos).HasForeignKey(e => e.ExemplarId);
        b.Entity<Emprestimo>().HasOne(e => e.Funcionario).WithMany().HasForeignKey(e => e.FuncionarioId);
        b.Entity<Penalidade>().HasOne(p => p.Emprestimo).WithOne(e => e.Penalidade).HasForeignKey<Penalidade>(p => p.EmprestimoId);
    }
}
