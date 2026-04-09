using System.ComponentModel.DataAnnotations;

namespace BluxApi.DTOs;

/// <summary>
/// DTO de entrada para solicitação de redefinição de senha.
/// Usado no endpoint: POST /auth/esqueceu-senha
///
/// Este é o PRIMEIRO passo do fluxo "esqueci minha senha":
///   1. POST /auth/esqueceu-senha      → este DTO (informa o e-mail)
///   2. Sistema envia token por e-mail
///   3. POST /auth/redefinir-senha     → RedefinirSenhaDTO (token + nova senha)
///
/// ⚠️ Regra de segurança crítica — resposta SEMPRE genérica:
///   "Se este e-mail estiver cadastrado, você receberá as instruções em breve."
///   → Independente de o e-mail existir ou não no banco
///   → Evita enumeração de usuários (user enumeration attack)
///   → O atacante NUNCA saberá se um e-mail está cadastrado neste endpoint
///
/// ⚠️ Proteção contra abuso:
///   - Rate limiting: máx. 3 solicitações por e-mail / hora
///   - Rate limiting: máx. 10 solicitações por IP / hora
///   - Token com expiração curta: 1~2 horas (configurável no appsettings.json)
///   - Token de uso único: invalidado após uso bem-sucedido
/// </summary>
public class EsqueceuSenhaDTO
{
    /// <summary>
    /// E-mail do usuário que deseja redefinir a senha.
    ///
    /// [Required]     → campo obrigatório
    /// [EmailAddress] → valida o formato antes de qualquer processamento
    ///                  evita consultas desnecessárias ao banco
    ///                  evita envios para endereços inválidos
    /// [StringLength] → máximo 150 caracteres
    ///                  consistente com LoginDTO e RegistroUsuarioDTO
    ///
    /// No serviço:
    ///   1. Buscar usuário pelo e-mail
    ///   2. Se NÃO encontrado → retornar 200 OK (resposta genérica) sem fazer nada
    ///   3. Se encontrado     → gerar token, salvar no banco, disparar e-mail
    ///   4. Retornar 200 OK   → mesma resposta nos dois casos
    ///
    /// ⚠️ Normalizar antes da consulta:
    ///    dto.UsuarioEmail.Trim().ToLowerInvariant()
    /// </summary>
    [Required(ErrorMessage = "O e-mail é obrigatório")]
    [EmailAddress(ErrorMessage = "E-mail inválido")]
    [StringLength(150, ErrorMessage = "O e-mail deve ter no máximo 150 caracteres")]
    public string UsuarioEmail { get; set; } = string.Empty;
}
