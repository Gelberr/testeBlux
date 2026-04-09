using BluxApi.Infraestrutura.Data_Context;
using BluxApi.Servicos;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();


//builder.Services.AddSwaggerGen();
// ? Swagger com suporte a JWT
builder.Services.AddSwaggerGen(options =>
{

    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "BluxApi",
        Version = "v1",
        Description = "API de autenticação e gerenciamento do sistema Blux"
    });

    // Define o esquema de segurança JWT no Swagger
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Insira o token JWT assim: Bearer {seu token}"
    });

    // Exige o token em todas as requisições protegidas
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// ? CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirTudo", policy =>
    {
        // ? Permissiva — libera TUDO (boa para desenvolvimento)
        policy.AllowAnyOrigin()    // qualquer domínio
              .AllowAnyMethod()    // GET, POST, PUT, DELETE...
              .AllowAnyHeader();   // qualquer header

        // ? Restritiva — libera apenas origens específicas (recomendada para produção)
        //policy.WithOrigins("https://meuapp.com", "https://admin.meuapp.com")
        //      .AllowAnyMethod()
        //      .AllowAnyHeader();
    });
});

// ? Lê e valida a chave JWT antes de registrar os serviços
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("Jwt:Key não configurado no appsettings");

if (jwtKey.Length < 32)
    throw new InvalidOperationException("Jwt:Key deve ter no mínimo 32 caracteres");

//--------- Registra o TokenService para ser injetado nos controllers
builder.Services.AddScoped<ServicosToken>();
builder.Services.AddScoped<IAutenticacaoServico, AutenticacaoServico>();
//----------
builder.Services.AddScoped<ICategoriaServico, CategoriaServico>();
builder.Services.AddScoped<IEquipamentoServico,EquipamentoServico>();
builder.Services.AddScoped<EquipamentoExportService>();

// Configura a autenticação JWT
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            // Valida se o "Issuer" do token bate com o configurado
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],

            // Valida se o "Audience" do token bate com o configurado
            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"],

            // Valida a assinatura do token com a chave secreta
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!)
            ),

            // Valida se o token não está expirado
            ValidateLifetime = true

            // ? Zera a tolerância de clock skew — o token expira exatamente no tempo configurado
            // Por padrão o .NET adiciona 5 minutos extras, o que pode ser indesejado
            //ClockSkew = TimeSpan.Zero
        };
    });


// Adicionando o contexto do banco de dados para MySQL
var connectionMySql = builder.Configuration.GetConnectionString("MySqlConnection")
    ?? throw new InvalidOperationException("Connection string 'MySqlConnection' não encontrada.");// ? Falha rápida com mensagem clara

var mysqlVersion = builder.Configuration["MySqlVersion"] ?? "8.0.0";
var version = new Version(mysqlVersion);

builder.Services.AddDbContext<BluxDbContext>(options =>
    options.UseMySql(connectionMySql, new MySqlServerVersion(version)));// Substitua "8.0.0" pela versão do MySQL que você está usando

//builder.Services.AddDbContext<BluxDbContext>(options =>
//    options.UseMySql(connectionMySql, ServerVersion.AutoDetect(connectionMySql)));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    // ? Em produção, retorna 500 genérico sem expor stack trace
    app.UseExceptionHandler("/error");
}

app.UseHttpsRedirection();

//app.UseRouting();

app.UseCors("PermitirTudo");  // ? Antes de UseAuthorization

// IMPORTANTE: A ordem importa! Authentication ANTES de Authorization
app.UseAuthentication(); // Quem é você?

app.UseAuthorization();  // O que você pode fazer?

app.MapControllers();

app.Run();
