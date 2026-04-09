using BluxApi.DTOs;
using BluxApi.Models_Domain.Entities;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace BluxApi.Servicos;

/// <summary>
/// Responsável exclusivamente por GERAR tokens JWT após autenticação bem-sucedida.
/// Lê as configurações do appsettings.json e assina o token com HMAC-SHA256.
/// Segue o princípio da responsabilidade única (SRP) — só gera token, nada mais.
/// </summary>
public class ServicosToken
{
    // Acessa as configurações do appsettings.json (seção "Jwt")
    // Injetado via DI — IConfiguration é registrado automaticamente pelo ASP.NET
    private readonly IConfiguration _configuration;

    /// <summary>
    /// Construtor — injeta IConfiguration para leitura das configurações JWT.
    /// </summary>
    public ServicosToken(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    /// <summary>
    /// Gera um token JWT assinado com as informações (claims) do usuário.
    /// Retorna um AuthResponseDTO com o token e dados do usuário para o front-end.
    /// </summary>
    public AuthResponseDTO GerarToken(Usuario usuario)
    {
        // ── Leitura das configurações ─────────────────────────────
        // Usa o operador ?? throw para falhar imediatamente com mensagem clara
        // Muito melhor que o ! (null-forgiving) que silencia o erro em runtime
        // ⚠️ Se qualquer chave estiver ausente no appsettings, a exceção é lançada aqui
        var jwtKey = _configuration["Jwt:Key"]
            ?? throw new InvalidOperationException("Jwt:Key não configurado no appsettings");

        var issuer = _configuration["Jwt:Issuer"]
            ?? throw new InvalidOperationException("Jwt:Issuer não configurado no appsettings");

        var audience = _configuration["Jwt:Audience"]
            ?? throw new InvalidOperationException("Jwt:Audience não configurado no appsettings");

        // ExpiracaoHoras controla por quanto tempo o token será válido
        // Valor típico: 1h para produção, 24h para desenvolvimento
        var expiracaoHoras = int.Parse(
            _configuration["Jwt:ExpiracaoHoras"]
            ?? throw new InvalidOperationException("Jwt:ExpiracaoHoras não configurado no appsettings")
        );

        // ── Validação do tamanho da chave ─────────────────────────
        // HMAC-SHA256 exige chave de no mínimo 256 bits = 32 caracteres UTF-8
        // Chaves curtas são fracas e podem ser quebradas por brute force
        if (jwtKey.Length < 32)
            throw new InvalidOperationException("Jwt:Key deve ter no mínimo 32 caracteres");

        // ── Preparação da chave de assinatura ─────────────────────
        // Converte a chave secreta (string) em bytes para uso criptográfico
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));

        // Define o algoritmo de assinatura — HmacSha256 é o padrão da indústria para JWTs
        // A assinatura garante que o token não foi adulterado após a emissão
        var credenciais = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        // ── Definição das claims ──────────────────────────────────
        // Claims são pares chave-valor embutidos no payload do token (parte central)
        // O front-end pode decodificar e ler essas informações sem chamar a API
        // O ASP.NET usa ClaimTypes.Role automaticamente para o [Authorize(Roles = "...")]
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.UsuarioId.ToString()), // ID — usado para identificar o usuário nas requisições
            new Claim(ClaimTypes.Name,           usuario.UsuarioNome),          // Nome — exibição no front-end
            new Claim(ClaimTypes.Email,          usuario.UsuarioEmail),         // E-mail — identificação alternativa
            new Claim(ClaimTypes.Role,           usuario.UsuarioRole)           // Role — usado pelo [Authorize(Roles = "Admin")]
        };

        // ── Tempo de expiração ────────────────────────────────────
        // Sempre em UTC para consistência entre fusos horários
        // Após essa data/hora, o token é rejeitado automaticamente pelo middleware
        var expiracao = DateTime.UtcNow.AddHours(expiracaoHoras);

        // ── Construção do token ───────────────────────────────────
        // JwtSecurityToken monta o token com header + payload + signature
        // Formato final: Base64(header).Base64(payload).Base64(signature)
        var token = new JwtSecurityToken(
            issuer: issuer,      // quem emitiu o token (ex: "BluxApi")
            audience: audience,    // para quem o token é válido (ex: "BluxApp")
            claims: claims,      // informações do usuário no payload
            expires: expiracao,   // data/hora de expiração
            signingCredentials: credenciais  // assinatura — garante integridade
        );

        // ── Serialização ──────────────────────────────────────────
        // Converte o objeto JwtSecurityToken para a string no formato padrão:
        // xxxxx.yyyyy.zzzzz (header.payload.signature — cada parte em Base64Url)
        var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

        // ── Retorno ───────────────────────────────────────────────
        // AuthResponseDTO reúne o token + dados do usuário para o front-end
        // O front-end usa UsuarioRole para exibir/esconder menus
        // e o Token para enviar no header Authorization: Bearer {token}
        return new AuthResponseDTO
        {
            UsuarioId = usuario.UsuarioId,
            Token = tokenString,
            Expiracao = expiracao,
            UsuarioNome = usuario.UsuarioNome,
            UsuarioEmail = usuario.UsuarioEmail,
            UsuarioRole = usuario.UsuarioRole
        };
    }
}
