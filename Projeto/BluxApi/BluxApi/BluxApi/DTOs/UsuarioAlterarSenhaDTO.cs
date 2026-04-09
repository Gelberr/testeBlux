using System.ComponentModel.DataAnnotations;

namespace BluxApi.DTOs;

/// <summary>
/// DTO para o fluxo de alteração de senha autenticada.
/// Usado no endpoint: PATCH /usuarios/alterar-senha
///
/// Fluxo esperado no serviço:
///   1. Buscar o usuário autenticado pelo Id extraído do JWT
///   2. Verificar se UsuarioSenhaAtual confere com o hash no banco via BCrypt.Verify()
///   3. Gerar novo hash de NovaSenha via BCrypt.HashPassword()
///   4. Salvar o novo hash — nunca salvar a senha em texto puro
///
/// Diferente do fluxo de redefinição de senha (reset via token por e-mail),
/// este endpoint exige que o usuário esteja autenticado e saiba a senha atual.
/// </summary>
public class UsuarioAlterarSenhaDTO
{
    /// <summary>
    /// Senha atual do usuário em texto puro.
    /// Usada para verificar a identidade antes de permitir a alteração —
    /// impede que um terceiro com acesso à sessão altere a senha sem saber a atual.
    ///
    /// No serviço: BCrypt.Verify(UsuarioSenhaAtual, usuario.UsuarioSenha)
    ///
    /// [Required]     → campo obrigatório — não pode ser vazio
    /// [StringLength] → mínimo 6, máximo 100 — validação de comprimento
    ///
    /// ⚠️ Nunca logar, persistir ou retornar esta propriedade em nenhum ponto do fluxo.
    /// </summary>
    [Required(ErrorMessage = "A senha atual é obrigatória")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "A senha deve ter entre 6 e 100 caracteres")]
    public string UsuarioSenhaAtual { get; set; } = string.Empty;

    /// <summary>
    /// Nova senha escolhida pelo usuário em texto puro.
    /// Após validação, deve ser hasheada com BCrypt antes de salvar no banco.
    ///
    /// No serviço: usuario.UsuarioSenha = BCrypt.HashPassword(NovaSenha)
    ///
    /// [Required]     → campo obrigatório
    /// [StringLength] → mínimo 6, máximo 100
    ///
    /// ⚠️ Nunca salvar em texto puro — sempre hashear antes de persistir.
    /// </summary>
    [Required(ErrorMessage = "A nova senha é obrigatória")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "A senha deve ter entre 6 e 100 caracteres")]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{6,}$",ErrorMessage = "A senha deve conter pelo menos uma letra maiúscula, uma minúscula e um número")]
    public string NovaSenha { get; set; } = string.Empty;

    /// <summary>
    /// Confirmação da nova senha — deve ser idêntica a NovaSenha.
    /// Validada no nível do DTO via [Compare] — erro retornado antes de chegar ao serviço.
    ///
    /// [Required] → campo obrigatório
    /// [Compare]  → compara com NovaSenha usando nameof (refactor-safe)
    ///              se os valores forem diferentes, retorna 400 Bad Request automaticamente
    ///
    /// ⚠️ Este campo NÃO precisa ser enviado ao serviço — serve apenas para validação
    ///    no modelo antes de processar a requisição.
    /// </summary>
    [Required(ErrorMessage = "A confirmação é obrigatória")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "A senha deve ter entre 6 e 100 caracteres")]
    [Compare(nameof(NovaSenha), ErrorMessage = "As senhas não conferem")] // nameof → refactor-safe
    public string ConfirmarNovaSenha { get; set; } = string.Empty;
}
