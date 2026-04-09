using System.ComponentModel.DataAnnotations;

namespace BluxApi.DTOs;

/// <summary>
/// DTO de entrada para redefinição de senha via token enviado por e-mail.
/// Usado no endpoint: POST /auth/redefinir-senha
///
/// Diferença entre os dois fluxos de senha:
/// ┌─────────────────────────────┬──────────────────────────────────────┐
/// │ UsuarioAlterarSenhaDTO      │ RedefinirSenhaDTO                    │
/// ├─────────────────────────────┼──────────────────────────────────────┤
/// │ Usuário AUTENTICADO (JWT)   │ Usuário NÃO autenticado              │
/// │ Exige a senha atual         │ Exige token recebido por e-mail      │
/// │ PATCH /usuarios/alterar-senha│ POST /auth/redefinir-senha          │
/// │ Endpoint protegido [Authorize]│ Endpoint público                   │
/// └─────────────────────────────┴──────────────────────────────────────┘
///
/// Fluxo completo:
///   1. POST /auth/solicitar-redefinicao → usuário informa o e-mail
///   2. Sistema gera token e envia por e-mail (com prazo de expiração)
///   3. Usuário clica no link → abre formulário de nova senha
///   4. POST /auth/redefinir-senha → envia este DTO com token + nova senha
///   5. Sistema valida token, gera novo hash e salva
/// </summary>
public class RedefinirSenhaDTO
{
    /// <summary>
    /// Token recebido por e-mail para validar a identidade do usuário.
    /// Gerado no fluxo de "esqueci minha senha" e armazenado (hasheado)
    /// no banco junto com sua data de expiração.
    ///
    /// [Required] → campo obrigatório — sem token não há como validar
    ///
    /// No serviço, a validação envolve:
    ///   1. Buscar usuário cujo TokenRedefinicaoSenha confere com este valor
    ///   2. Verificar se TokenRedefinicaoExpiracao > DateTime.UtcNow
    ///   3. Após uso: limpar token e expiração do banco (invalidar reuso)
    ///
    /// ⚠️ Token deve ter uso único — após redefinição bem-sucedida,
    ///    limpar os campos: TokenRedefinicaoSenha = null
    ///                      TokenRedefinicaoExpiracao = null
    /// </summary>
    [Required(ErrorMessage = "O token é obrigatório")]
    public string UsuarioToken { get; set; } = string.Empty;

    /// <summary>
    /// Nova senha escolhida pelo usuário em texto puro.
    /// Hasheada com BCrypt antes de ser persistida no banco.
    ///
    /// [Required]     → campo obrigatório
    /// [StringLength] → mínimo 6, máximo 100 caracteres
    ///
    /// No serviço: usuario.UsuarioSenha = BCrypt.HashPassword(dto.NovaSenha)
    ///
    /// ⚠️ Nunca persistir em texto puro.
    /// </summary>
    [Required(ErrorMessage = "A nova senha é obrigatória")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "A senha deve ter entre 6 e 100 caracteres")]
    public string NovaSenha { get; set; } = string.Empty;

    /// <summary>
    /// Confirmação da nova senha — deve ser idêntica a NovaSenha.
    /// Validada no nível do DTO antes de chegar ao serviço.
    ///
    /// [Required] → campo obrigatório
    /// [Compare]  → ⚠️ usar nameof(NovaSenha) em vez de "NovaSenha" (string literal)
    ///              nameof é refactor-safe: se renomear a propriedade,
    ///              o compilador aponta o erro — com string literal, quebra silenciosamente
    ///
    /// ⚠️ Este campo NÃO é mapeado para a entidade — apenas validação no DTO.
    /// </summary>
    [Required(ErrorMessage = "A confirmação de senha é obrigatória")]
    [Compare(nameof(NovaSenha), ErrorMessage = "As senhas não coincidem")] // ✅ nameof → refactor-safe
    public string ConfirmarSenha { get; set; } = string.Empty;
}
