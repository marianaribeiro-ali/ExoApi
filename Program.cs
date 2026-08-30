
using Exo.WebApi.Contexts;
using Exo.WebApi.Repository;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCors(options =>
{
    options.AddPolicy("ExoApiPolicy", policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddScoped<ExoContext, ExoContext>();

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Forma de autenticação.
builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = "JwtBearer";
        options.DefaultChallengeScheme = "JwtBearer";
    })

    // Parâmetros de validação do token.
    .AddJwtBearer("JwtBearer", options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            // Valida quem está emitindo o token.
            ValidateIssuer = true,
            ValidIssuer = "exoapi.webapi",

            // Valida quem está recebendo o token.
            ValidateAudience = true,
            ValidAudience = "exoapi.webapi",

            // Valida o tempo de expiração.
            ValidateLifetime = true,

            // Valida a chave utilizada para assinar o token.
            ValidateIssuerSigningKey = true,

            // Chave utilizada para validar o token.
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes("exoapi-chave-autenticacao")
            )
        };
    });

// Serviço do Repository de Projetos.
builder.Services.AddTransient<ProjetoRepository, ProjetoRepository>();

// Serviço do Repository de Usuários.
builder.Services.AddTransient<UsuarioRepository, UsuarioRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseRouting();
app.UseCors("ExoApiPolicy");

// Habilita autenticação.
app.UseAuthentication();

// Habilita autorização.
app.UseAuthorization();

app.MapControllers();

app.Run();

