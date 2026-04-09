using System.ComponentModel.DataAnnotations;

namespace BluxApi.DTOs;

/// <summary>
/// DTO de entrada para autenticação de usuário existente.
/// Usado no endpoint: POST /auth/login
///
/// Fluxo:
///   1. Cliente envia e-mail + senha em texto puro (via HTTPS)
///   2. Serviço busca usuário pelo e-mail
///   3. BCrypt.Verify(senhaEnviada, hashNoBanco) valida a senha
///   4. JWT é gerado e retornado via TokenDTO
///
/// ⚠️ Segurança no endpoint:
///   - Sempre usar HTTPS — nunca expor este DTO em HTTP puro
///   - Resposta de erro GENÉRICA: "E-mail ou senha inválidos"
///     → nunca informar se foi o e-mail ou a senha que errou
///     → evita enumeração de usuários cadastrados
///   - Considerar rate limiting (ex: 5 tentativas / minuto por IP)
///     para mitigar ataques de força bruta
/// </summary>
public class LoginDTO
{
    /// <summary>
    /// E-mail cadastrado — usado como identificador único de login.
    ///
    /// [Required]     → campo obrigatório
    /// [EmailAddress] → valida o formato antes de consultar o banco
    ///                  evita queries desnecessárias com strings malformadas
    /// [StringLength] → máximo 150 caracteres
    ///                  consistente com a entidade Usuario e coluna no banco
    ///
    /// No serviço: buscar via FirstOrDefaultAsync(u => u.UsuarioEmail == dto.UsuarioEmail)
    ///
    /// ⚠️ Normalizar antes da consulta para evitar duplicidade por capitalização:
    ///    dto.UsuarioEmail.ToLowerInvariant()  (se o banco também salva em lowercase)
    /// </summary>
    [Required(ErrorMessage = "O e-mail é obrigatório")]
    [EmailAddress(ErrorMessage = "E-mail inválido")]
    [StringLength(150, ErrorMessage = "O e-mail deve ter no máximo 150 caracteres")]
    public string UsuarioEmail { get; set; } = string.Empty;

    /// <summary>
    /// Senha do usuário em texto puro — comparada com o hash salvo no banco.
    ///
    /// [Required]     → campo obrigatório
    /// [StringLength] → mínimo 6, máximo 100 caracteres
    ///                  deve ser idêntico ao [StringLength] do RegistroUsuarioDTO
    ///                  para não rejeitar senhas que foram aceitas no cadastro
    ///
    /// No serviço: BCrypt.Verify(dto.UsuarioSenha, usuario.UsuarioSenha)
    ///
    /// ⚠️ Nunca logar, comparar diretamente (sem BCrypt) ou persistir esta propriedade.
    /// ⚠️ Tempo de resposta do BCrypt.Verify() é propositalmente lento (work factor)
    ///    — não interpretar como lentidão do sistema.
    /// </summary>
    [Required(ErrorMessage = "A senha é obrigatória")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "A senha deve ter entre 6 e 100 caracteres")]
    public string UsuarioSenha { get; set; } = string.Empty;
}
