using System.ComponentModel.DataAnnotations;

namespace BluxApi.DTOs;

/// <summary>
/// DTO de entrada para cadastro de novo usuário.
/// Usado no endpoint: POST /auth/registro
///
/// Princípios de segurança aplicados:
///   ✅ Senha nunca é salva em texto puro — hasheada via BCrypt no serviço
///   ✅ Role não é definida pelo cliente — atribuída pelo sistema (ex: "User")
///   ✅ Status não é definido pelo cliente — atribuído pelo sistema (ex: "Ativo")
///   ✅ Confirmação de senha validada no nível do DTO via [Compare]
///   ✅ E-mail validado via [EmailAddress] antes de chegar ao serviço
///
/// Campos definidos pelo SISTEMA (não expostos neste DTO):
///   - UsuarioRole    → sempre "User" no cadastro comum
///   - UsuarioStatus  → sempre "Ativo" no cadastro inicial
///   - DataCadastro   → DateTime.UtcNow no momento do registro
/// </summary>
public class RegistroUsuarioDTO
{
    /// <summary>
    /// Nome completo do usuário — exibido na interface.
    ///
    /// [Required]     → campo obrigatório
    /// [StringLength] → máximo 100 caracteres
    ///                  deve ser consistente com a entidade Usuario
    ///                  e com o tamanho da coluna no banco
    /// </summary>
    [Required(ErrorMessage = "O nome é obrigatório")]
    [StringLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres")]
    public string UsuarioNome { get; set; } = string.Empty;

    /// <summary>
    /// E-mail do usuário — usado como identificador de login.
    /// Deve ser único no banco (garantido pelo índice no BluxDbContext).
    ///
    /// [Required]      → campo obrigatório
    /// [EmailAddress]  → valida o formato (ex: usuario@dominio.com)
    ///                   rejeita strings sem "@" ou domínio inválido
    /// [StringLength]  → máximo 150 caracteres
    ///                   deve ser consistente com a coluna no banco
    ///
    /// No serviço: verificar duplicidade via AnyAsync() antes de salvar
    /// ex: _context.Usuarios.AnyAsync(u => u.UsuarioEmail == dto.UsuarioEmail)
    /// </summary>
    [Required(ErrorMessage = "O e-mail é obrigatório")]
    [EmailAddress(ErrorMessage = "E-mail inválido")]
    [StringLength(150, ErrorMessage = "O e-mail deve ter no máximo 150 caracteres")]
    public string UsuarioEmail { get; set; } = string.Empty;

    /// <summary>
    /// Senha do usuário em texto puro — hasheada antes de persistir.
    ///
    /// [Required]     → campo obrigatório
    /// [StringLength] → mínimo 6, máximo 100 caracteres
    ///
    /// No serviço: usuario.UsuarioSenha = BCrypt.HashPassword(dto.UsuarioSenha)
    ///
    /// ⚠️ Nunca logar, retornar ou persistir esta propriedade em texto puro.
    /// </summary>
    [Required(ErrorMessage = "A senha é obrigatória")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "A senha deve ter entre 6 e 100 caracteres")]
    public string UsuarioSenha { get; set; } = string.Empty;

    /// <summary>
    /// Confirmação da senha — deve ser idêntica a UsuarioSenha.
    /// Validada no nível do DTO, antes de chegar ao serviço.
    ///
    /// [Required] → campo obrigatório
    /// [Compare]  → compara com UsuarioSenha usando nameof (refactor-safe)
    ///              divergência retorna 400 Bad Request automaticamente
    ///              via ModelState antes de executar qualquer lógica
    ///
    /// ⚠️ Este campo NÃO deve ser mapeado para a entidade Usuario.
    ///    Serve apenas para validação no momento do cadastro.
    /// </summary>
    [Required(ErrorMessage = "A confirmação de senha é obrigatória")]
    [Compare(nameof(UsuarioSenha), ErrorMessage = "As senhas não conferem")]
    public string ConfirmarSenha { get; set; } = string.Empty;

    // UsuarioRole REMOVIDO intencionalmente:
    //   ❌ Nunca deixar o cliente definir sua própria Role
    //   ✅ Role atribuída pelo sistema no serviço: usuario.UsuarioRole = "User"
    //   ✅ Promoção para "Admin" feita por endpoint exclusivo com [Authorize(Roles = "Admin")]
}
