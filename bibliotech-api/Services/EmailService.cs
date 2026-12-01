using System.Net;
using System.Net.Mail;

namespace BiblioTech.Api.Services;

public class EmailService(IConfiguration config, ILogger<EmailService> logger)
{
    public async Task Enviar(string para, string assunto, string corpoHtml)
    {
        var host = config["Smtp:Host"];
        if (string.IsNullOrWhiteSpace(host))
        {
            logger.LogWarning("SMTP não configurado. E-mail para {Para}: {Assunto}\n{Corpo}", para, assunto, corpoHtml);
            return;
        }

        using var cliente = new SmtpClient(host, config.GetValue("Smtp:Porta", 587))
        {
            EnableSsl = config.GetValue("Smtp:Ssl", true),
            Credentials = new NetworkCredential(config["Smtp:Usuario"], config["Smtp:Senha"])
        };
        var mensagem = new MailMessage(config["Smtp:Remetente"] ?? config["Smtp:Usuario"]!, para, assunto, corpoHtml) { IsBodyHtml = true };
        await cliente.SendMailAsync(mensagem);
    }
}
