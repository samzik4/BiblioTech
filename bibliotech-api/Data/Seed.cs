using BiblioTech.Api.Infra;
using BiblioTech.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BiblioTech.Api.Data;

public static class Seed
{
    public const string AdminEmail = "admin@gmail.com";
    public const string AdminSenha = "admin";

    /// <summary>Cria o funcionário administrador padrão se ele ainda não existir.</summary>
    public static async Task Executar(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        if (await db.Funcionarios.AnyAsync(f => f.Email == AdminEmail))
            return;

        var admin = new Funcionario
        {
            Nome = "Administrador",
            Cpf = "00000000000",
            DataAdmissao = Hoje.Data,
            Telefone = "00000000000",
            Email = AdminEmail
        };
        admin.SenhaHash = new PasswordHasher<Funcionario>().HashPassword(admin, AdminSenha);

        db.Funcionarios.Add(admin);
        await db.SaveChangesAsync();
    }
}
