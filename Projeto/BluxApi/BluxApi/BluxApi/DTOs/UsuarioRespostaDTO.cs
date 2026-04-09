namespace BluxApi.DTOs;

/// <summary>
/// DTO de resposta para dados públicos do usuário.
/// Retornado nos endpoints: GET /usuarios, GET /usuarios/{id}, etc.
///
/// Princípio fundamental: NUNCA expõe dados sensíveis ao cliente.
/// Campos omitidos intencionalmente:
///   ❌ UsuarioSenha            — hash BCrypt nunca trafega na resposta
///   ❌ TokenRedefinicaoSenha   — token interno de reset, não é dado público
///   ❌ TokenRedefinicaoExpiracao — idem
///   ❌ DataExclusao            — detalhe interno de soft delete
/// </summary>
public class UsuarioRespostaDTO
{
    /// <summary>
    /// Identificador único do usuário.
    /// Usado pelo front-end para operações como editar, deletar, etc.
    /// </summary>
    public int UsuarioId { get; set; }

    /// <summary>
    /// Nome completo do usuário — exibido na interface.
    /// </summary>
    public string UsuarioNome { get; set; } = string.Empty;

    /// <summary>
    /// E-mail do usuário — exibido no perfil.
    /// Não é retornado o hash nem a senha — apenas o e-mail puro.
    /// </summary>
    public string UsuarioEmail { get; set; } = string.Empty;

    /// <summary>
    /// Nível de acesso do usuário (ex: "User", "Admin").
    /// Usado pelo front-end para exibir/ocultar funcionalidades por role.
    /// Retornado como string — mais legível que um enum int na resposta JSON.
    /// </summary>
    public string UsuarioRole { get; set; } = string.Empty;

    /// <summary>
    /// Status da conta em formato legível (ex: "Ativo", "Inativo").
    /// Retornado como string — evita que o front-end precise mapear um int de enum.
    /// No serviço, converte via: usuario.UsuarioStatus.ToString()
    /// </summary>
    public string UsuarioStatus { get; set; } = string.Empty;

    /// <summary>
    /// Data de cadastro do usuário com fuso horário explícito.
    /// DateTimeOffset é preferível a DateTime em respostas de API porque:
    ///   ✅ Inclui o offset do fuso (ex: 2025-01-15T10:30:00-03:00)
    ///   ✅ Evita ambiguidade de interpretação pelo cliente
    ///   ✅ Clientes em diferentes fusos horários exibem o horário correto
    /// No serviço, converte via: new DateTimeOffset(usuario.DataCadastro, TimeSpan.Zero)
    /// </summary>
    public DateTimeOffset UsuarioDataCadastro { get; set; }
}
