using System.Text;
using BiblioTech.Api.Data;
using BiblioTech.Api.Infra;
using BiblioTech.Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("default")!;
builder.Services.AddDbContext<AppDbContext>(o => o.UseMySql(connectionString, new MySqlServerVersion(new Version(8, 4)), m => m.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery)));

builder.Services.AddControllers().ConfigureApiBehaviorOptions(o =>
    o.InvalidModelStateResponseFactory = _ => new BadRequestObjectResult(new { mensagem = "Dados enviados em formato inválido." }));

var chave = builder.Configuration["Jwt:Chave"];
if (string.IsNullOrWhiteSpace(chave) || chave.Length < 32)
    throw new InvalidOperationException("Configure Jwt:Chave com pelo menos 32 caracteres.");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o =>
{
    o.TokenValidationParameters = new TokenValidationParameters
    {
        ValidIssuer = "bibliotech",
        ValidAudience = "bibliotech",
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(chave)),
        ClockSkew = TimeSpan.FromMinutes(1)
    };
    o.Events = new JwtBearerEvents
    {
        OnTokenValidated = async ctx =>
        {
            // Funcionário inativado perde o acesso na hora, mesmo com token ainda válido
            var id = ctx.Principal?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var db = ctx.HttpContext.RequestServices.GetRequiredService<AppDbContext>();
            if (!int.TryParse(id, out var funcionarioId) || !await db.Funcionarios.AnyAsync(f => f.Id == funcionarioId && f.Ativo))
                ctx.Fail("Acesso inativo.");
        },
        OnChallenge = async ctx =>
        {
            ctx.HandleResponse();
            ctx.Response.StatusCode = 401;
            await ctx.Response.WriteAsJsonAsync(new { mensagem = "Sessão expirada. Faça login novamente." });
        }
    };
});
builder.Services.AddAuthorization();

builder.Services.AddCors(o => o.AddDefaultPolicy(p =>
    p.WithOrigins(builder.Configuration.GetSection("Cors").Get<string[]>() ?? ["http://localhost:5173"]).AllowAnyHeader().AllowAnyMethod()));

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<UsuarioLogado>();
builder.Services.AddScoped<EmailService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<UsuarioService>();
builder.Services.AddScoped<FuncionarioService>();
builder.Services.AddScoped<GeneroService>();
builder.Services.AddScoped<LocalizacaoService>();
builder.Services.AddScoped<FornecedorService>();
builder.Services.AddScoped<DoadorService>();
builder.Services.AddScoped<LivroService>();
builder.Services.AddScoped<ExemplarService>();
builder.Services.AddScoped<AquisicaoService>();
builder.Services.AddScoped<EmprestimoService>();
builder.Services.AddScoped<PainelService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(o =>
{
    o.SwaggerDoc("v1", new OpenApiInfo { Title = "BiblioTech API", Version = "v1" });
    o.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http, Scheme = "bearer", BearerFormat = "JWT", In = ParameterLocation.Header
    });
    o.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        [new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" } }] = []
    });
});

var app = builder.Build();

await Seed.Executar(app.Services);

app.UseMiddleware<ErroMiddleware>();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapGet("/api/saude", () => Results.Ok(new { status = "ok" }));

app.Run();
