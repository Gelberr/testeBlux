namespace BluxApi.DTOs;

/// <summary>
/// DTO de saída retornado após autenticação bem-sucedida.
/// Usado nas respostas dos endpoints:
///   POST /auth/login     → 200 OK  + AuthResponseDTO
///   POST /auth/registro  → 201 Created + AuthResponseDTO
///
/// Este DTO representa o "passaporte" do usuário:
///   - O Token JWT é usado em TODAS as requisições autenticadas subsequentes
///   - O front-end armazena este response e usa o Token no header:
///     Authorization: Bearer {Token}
///
/// ⚠️ Dados que NUNCA devem aparecer neste DTO:
///   - PasswordHash      → hash da senha
///   - TokenRedefinicao  → token de reset de senha
///   - Claims internas   → dados sensíveis do JWT payload
///   - RefreshToken      → se implementado, deve vir em HttpOnly Cookie
///                         nunca no body do response
/// </summary>
public class AuthResponseDTO
{
    /// <summary>
    /// ID do usuário autenticado.
    ///
    /// ✅ Útil para o front-end:
    ///   - Montar URLs de perfil: GET /usuarios/{UsuarioId}
    ///   - Referenciar o usuário em operações: PUT /usuarios/{UsuarioId}
    ///   - Armazenar localmente para evitar decodificar o JWT
    ///
    /// 💡 O UsuarioId também está dentro do JWT como claim "sub" (subject)
    ///    Retorná-lo aqui é uma conveniência para o front-end
    ///    evitando que ele precise decodificar o token para obter o ID
    /// </summary>
    public int UsuarioId { get; set; }

    /// <summary>
    /// Token JWT assinado pelo servidor.
    ///
    /// Estrutura do JWT (3 partes separadas por "."):
    ///   Header.Payload.Signature
    ///   eyJhbGci... . eyJ1c3VhcmlvSWQi... . xK9mP2r...
    ///
    /// O front-end deve:
    ///   1. Armazenar o token (preferencialmente em memória ou sessionStorage)
    ///   2. Enviar em TODA requisição autenticada:
    ///      Authorization: Bearer {Token}
    ///   3. Descartar ao expirar (verificar campo Expiracao)
    ///   4. Redirecionar para login ao receber 401 Unauthorized
    ///
    /// ⚠️ Recomendações de segurança:
    ///   - Preferir sessionStorage a localStorage (XSS mais contido)
    ///   - Nunca armazenar em cookie sem HttpOnly + Secure + SameSite
    ///   - Tempo de expiração curto: 15min ~ 1h (configurável no appsettings)
    ///   - Implementar refresh token para sessões longas
    /// </summary>
    public string Token { get; set; } = string.Empty;

    /// <summary>
    /// Data e hora de expiração do token JWT — em UTC.
    ///
    /// ✅ Retornar a expiração no response é boa prática:
    ///   - Front-end pode agendar logout automático
    ///   - Front-end pode exibir aviso de sessão expirando
    ///   - Front-end pode decidir renovar o token proativamente
    ///     antes de fazer uma requisição importante
    ///
    /// Deve ser consistente com o "exp" claim dentro do JWT:
    ///   var tokenDescriptor = new SecurityTokenDescriptor
    ///   {
    ///       Expires = DateTime.UtcNow.AddHours(1),  ← deve ser igual ao Expiracao
    ///       ...
    ///   };
    ///   dto.Expiracao = tokenDescriptor.Expires.Value;
    ///
    /// ⚠️ Sempre usar DateTime.UtcNow — nunca DateTime.Now
    ///    O JWT valida o "exp" em UTC internamente
    ///    Inconsistência de fuso causa tokens inválidos ou que nunca expiram
    /// </summary>
    public DateTime Expiracao { get; set; }

    /// <summary>
    /// Nome completo do usuário autenticado.
    ///
    /// ✅ Conveniência para o front-end:
    ///   - Exibir "Olá, João Silva" sem precisar de outra requisição
    ///   - Personalizar a interface imediatamente após o login
    ///
    /// 💡 Também pode estar no JWT como claim personalizada:
    ///    new Claim("nome", usuario.UsuarioNome)
    ///    Retornar aqui evita que o front decodifique o token
    /// </summary>
    public string UsuarioNome { get; set; } = string.Empty;

    /// <summary>
    /// E-mail do usuário autenticado.
    ///
    /// ✅ Útil para o front-end:
    ///   - Preencher formulários de perfil
    ///   - Confirmar qual conta está logada (multi-conta)
    ///   - Exibir e-mail mascarado: "j***@email.com"
    ///
    /// ⚠️ O e-mail já está no JWT como claim ClaimTypes.Email
    ///    Retornar aqui é uma conveniência — o dado não é duplicado
    ///    do ponto de vista de segurança pois o JWT já contém
    /// </summary>
    public string UsuarioEmail { get; set; } = string.Empty;

    /// <summary>
    /// Role (perfil de acesso) do usuário autenticado.
    /// Exemplos: "Admin", "Tecnico", "Visualizador"
    ///
    /// ✅ Usado pelo front-end para controle de acesso visual:
    ///   - Exibir/ocultar menus, botões e rotas
    ///   - Redirecionar para dashboard correto por perfil
    ///   ex: if (role === "Admin") → exibir painel de gestão
    ///
    /// ⚠️ IMPORTANTE — segurança em camadas:
    ///   O front-end usa a Role para UX (exibir ou ocultar elementos)
    ///   A API usa a Role para autorização REAL via [Authorize(Roles = "Admin")]
    ///   Nunca confiar apenas no controle do front — a API SEMPRE valida
    ///
    /// ⚠️ Se o usuário tiver múltiplas roles, este campo retorna apenas uma.
    ///    Para múltiplas roles, considerar:
    ///    public List<string> UsuarioRoles { get; set; } = [];
    /// </summary>
    public string UsuarioRole { get; set; } = string.Empty;
}
