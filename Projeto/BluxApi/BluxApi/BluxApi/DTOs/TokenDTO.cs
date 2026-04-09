namespace BluxApi.DTOs;

/// <summary>
/// DTO de resposta retornado ao cliente após autenticação bem-sucedida.
/// Usado no endpoint: POST /auth/login
///
/// Fluxo:
///   1. Cliente envia e-mail + senha
///   2. Serviço valida credenciais
///   3. Serviço gera o JWT e retorna este DTO ao cliente
///   4. Cliente armazena o token e o envia em toda requisição subsequente
///      via header: Authorization: Bearer {UsuarioToken}
///
/// ⚠️ Este DTO nunca carrega dados sensíveis além do token em si.
///    Dados do usuário (nome, role, etc.) são retornados via UsuarioRespostaDTO
///    ou já estão embutidos nas claims do JWT.
/// </summary>
public class TokenDTO
{
    /// <summary>
    /// JWT (JSON Web Token) gerado pelo sistema após autenticação.
    /// Estrutura interna do token (3 partes separadas por "."):
    ///
    ///   HEADER.PAYLOAD.SIGNATURE
    ///
    ///   Header  → algoritmo de assinatura (ex: HS256)
    ///   Payload → claims do usuário:
    ///               - NameIdentifier (UsuarioId)
    ///               - Email
    ///               - Role
    ///               - Expiration (exp)
    ///   Signature → garante que o token não foi adulterado
    ///
    /// O cliente deve:
    ///   ✅ Armazenar em memória (mais seguro) ou localStorage
    ///   ✅ Enviar via header: Authorization: Bearer {token}
    ///   ❌ Nunca armazenar em cookie sem flag HttpOnly
    ///   ❌ Nunca logar ou expor em URL params
    /// </summary>
    public string UsuarioToken { get; set; } = string.Empty;

    /// <summary>
    /// Data e hora exata de expiração do token — com fuso horário explícito.
    ///
    /// Por que DateTimeOffset em vez de DateTime?
    ///   ✅ Inclui offset do fuso (ex: 2025-01-15T16:00:00+00:00)
    ///   ✅ Evita ambiguidade — cliente em qualquer fuso interpreta corretamente
    ///   ✅ Consistente com a claim "exp" interna do JWT (Unix timestamp UTC)
    ///
    /// Uso pelo cliente (front-end):
    ///   - Comparar com DateTime.now() local para saber se o token expirou
    ///   - Acionar refresh de token proativamente antes da expiração
    ///   - Exibir aviso de "sessão expira em X minutos" na UI
    ///
    /// No serviço, gerado via:
    ///   new DateTimeOffset(DateTime.UtcNow.AddHours(N), TimeSpan.Zero)
    ///   onde N é o tempo de expiração configurado no appsettings.json
    /// </summary>
    public DateTimeOffset Expiracao { get; set; }
}
