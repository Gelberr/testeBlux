using System.ComponentModel.DataAnnotations;

namespace BluxApi.DTOs;

/// <summary>
/// DTO de entrada para atualização de dados do usuário autenticado.
/// Usado no endpoint: PUT /usuarios/{id}  ou  PUT /usuarios/perfil
///
/// Responsabilidades deste DTO:
///   ✅ Validar nome e e-mail
///   ✅ Expor apenas os campos que o usuário PODE alterar
///
/// Campos que NÃO estão neste DTO (intencionalmente omitidos):
///   - UsuarioId       → vem da URL (/usuarios/{id}) ou do JWT (claim sub)
///   - UsuarioRole     → nunca alterado pelo próprio usuário
///                        endpoint dedicado: PATCH /usuarios/{id}/role
///                        acessível apenas por Admin [Authorize(Roles = "Admin")]
///   - PasswordHash    → senha tem fluxo próprio:
///                        PATCH /usuarios/{id}/senha → AlterarSenhaDTO
///   - DataCadastro    → imutável após criação
///   - DataAlteracao   → definido pelo servidor: DateTime.UtcNow
///
/// ⚠️ Autorização no serviço — duas verificações obrigatórias:
///   1. O usuário autenticado só pode atualizar o próprio perfil:
///      var idDoToken = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!)
///      if (idDoToken != id) → retornar 403 Forbidden
///
///   2. Admin pode atualizar qualquer usuário (opcional, depende da regra de negócio)
/// </summary>
public class AtualizarUsuarioDTO
{
    /// <summary>
    /// Novo nome do usuário.
    ///
    /// [Required]     → campo obrigatório (PUT = substituição total do recurso)
    ///                  se fosse PATCH (atualização parcial), seria opcional
    /// [StringLength] → máximo 100 caracteres
    ///                  deve ser consistente com a coluna no banco
    ///
    /// No serviço: aplicar Trim() antes de salvar
    ///   usuario.UsuarioNome = dto.UsuarioNome.Trim()
    ///   Evita nomes com espaços acidentais: " João " → "João"
    /// </summary>
    [Required(ErrorMessage = "O nome é obrigatório")]
    [StringLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres")]
    public string UsuarioNome { get; set; } = string.Empty;

    /// <summary>
    /// Novo e-mail do usuário.
    ///
    /// [Required]      → campo obrigatório
    /// [EmailAddress]  → valida o formato: deve conter "@" e domínio válido
    ///                   ex: "joao@email.com" ✅ | "joaoemail.com" ❌
    ///                   ⚠️ valida formato, não verifica se o e-mail existe
    /// [StringLength]  → máximo 150 caracteres
    ///
    /// No serviço — verificações obrigatórias antes de salvar:
    ///
    ///   1. Normalizar:
    ///      dto.UsuarioEmail.Trim().ToLower()
    ///      Evita duplicatas por capitalização: "Joao@Email.com" == "joao@email.com"
    ///
    ///   2. Verificar duplicidade (excluindo o próprio usuário):
    ///      _context.Usuarios.AnyAsync(u =>
    ///          u.UsuarioEmail == emailNormalizado &&
    ///          u.UsuarioId != idDoUsuarioAtual)
    ///      → retornar 409 Conflict se outro usuário já usar este e-mail
    ///
    ///   3. Se o e-mail mudou e o sistema usa verificação de e-mail:
    ///      → marcar EmailVerificado = false
    ///      → enviar novo e-mail de confirmação
    ///      → invalidar o token JWT atual (e-mail é claim do token)
    /// </summary>
    [Required(ErrorMessage = "O e-mail é obrigatório")]
    [EmailAddress(ErrorMessage = "E-mail inválido")]
    [StringLength(150, ErrorMessage = "O e-mail deve ter no máximo 150 caracteres")]
    [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$",ErrorMessage = "E-mail inválido.")]
    public string UsuarioEmail { get; set; } = string.Empty;
}
