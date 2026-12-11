using Microsoft.EntityFrameworkCore;
using ProjetoAcompanhamento.Data;
using ProjetoAcompanhamento.Repositories;
using ProjetoAcompanhamento.Services;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer; // biblioteca JWT 
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models; 


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Para o swagger : Adicione antesdo builder,Builder Build()
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Para o Entify:
var connectionString = builder.Configuration.GetConnectionString("ConexaoPadrao");

builder.Services.AddDbContext<AppDbContext>(options =>
options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

//Registro de Injeções de dependência:
builder.Services.AddScoped<ILivroRepository, LivroRepository>();
builder.Services.AddScoped<ICategoriaRepository, CategoriaRepository>();

//Registro dos Serviços
builder.Services.AddScoped<ILivroService, LivroService>();

//Registro do Usuario
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();

//Configuração do JWT
var key = Encoding.ASCII.GetBytes(builder.Configuration["Jwt:Key"]);
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true, //Verifica se o token foi de fato assinado corretamento
            IssuerSigningKey = new SymmetricSecurityKey(key), // usa a chave secreta para validar o token
            ValidateIssuer = true, // valida quem criou o token
            ValidIssuer = builder.Configuration["Jwt:Issuer"], // quem criou o token
            ValidateAudience = true, // valida para quem o token foi criado
            ValidAudience = builder.Configuration["Jwt:Audience"], // para quem o token foi criado
        };
    });

//Configuração do botão swagger
builder.Services.AddSwaggerGen(c =>
{
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Bearer {token}"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                } //Define a chave do dicionario
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseStaticFiles(); // Habilita o uso de arquivos estáticos (como imagens, CSS, JS) na aplicação

app.UseDefaultFiles(); // Habilita o uso de arquivos padrão (como index.html) na aplicação

app.UseAuthentication(); // Adiciona a autenticação antes da autorização

app.UseAuthorization();

app.MapControllers();

app.Run();
