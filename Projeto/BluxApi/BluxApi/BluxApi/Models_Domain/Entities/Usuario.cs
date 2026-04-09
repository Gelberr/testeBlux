using BluxApi.Models_Domain.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BluxApi.Models_Domain.Entities;

/// <summary>
/// Representa um usuário do sistema (comum ou administrador).
/// Mapeada para a tabela "Usuarios" no banco de dados.
/// Inclui suporte a: autenticação JWT, redefinição de senha e soft delete.
/// </summary>
[Table("Usuarios")] // nome explícito — evita pluralização automática do EF
public class Usuario
{
    /// <summary>
    /// Chave primária — gerada automaticamente pelo banco (identity/auto_increment).
    /// Usada como claim NameIdentifier no token JWT.
    /// </summary>
    [Key]
    public int UsuarioId { get; set; }

    // ── Dados de identificação ────────────────────────────────────

    /// <summary>
    /// Nome completo do usuário.
    /// [Required]     → NOT NULL no banco + validação de modelo
    /// [StringLength] → varchar(100) no MySQL via migration
    /// </summary>
    [Required(ErrorMessage = "O nome é obrigatório")]
    [StringLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres")]
    public string UsuarioNome { get; set; } = string.Empty;

    /// <summary>
    /// E-mail usado como login — deve ser único no sistema.
    /// Unicidade configurada no DbContext via .HasIndex(u => u.UsuarioEmail).IsUnique().
    /// Sempre armazenado normalizado (lowercase + trim) — feito no serviço antes de salvar.
    /// [EmailAddress] valida o formato mas não faz consulta DNS.
    /// </summary>
    [Required(ErrorMessage = "O e-mail é obrigatório")]
    [EmailAddress(ErrorMessage = "Formato de e-mail inválido")]
    [StringLength(150, ErrorMessage = "O e-mail deve ter no máximo 150 caracteres")]
    public string UsuarioEmail { get; set; } = string.Empty;

    /// <summary>
    /// Senha armazenada como hash BCrypt — NUNCA em texto puro.
    /// BCrypt gera sempre 60 caracteres → [MaxLength(60)] → varchar(60) no MySQL.
    /// Verificada via BC.Verify(senhaDigitada, hashArmazenado) no serviço de autenticação.
    /// </summary>
    [Required(ErrorMessage = "A senha é obrigatória")]
    [MaxLength(60)] // BCrypt sempre gera exatamente 60 chars — tamanho fixo e seguro
    public string UsuarioSenha { get; set; } = string.Empty;

    // ── Controle de acesso ────────────────────────────────────────

    /// <summary>
    /// Nível de acesso do usuário no sistema.
    /// Valores possíveis: "User" (padrão) | "Admin"
    /// NUNCA definido pelo DTO — sempre controlado pelo serviço para evitar escalação de privilégios.
    /// [MaxLength(50)] necessário — sem ele o EF Core gera longtext no MySQL.
    /// </summary>
    [Required]
    [MaxLength(50)] // sem isso o EF gera longtext no MySQL — problema de performance e índice
    public string UsuarioRole { get; set; } = "User";

    // ── Redefinição de senha ──────────────────────────────────────

    /// <summary>
    /// Token temporário para fluxo de redefinição de senha ou confirmação de e-mail.
    /// ⚠️ NÃO é o JWT de autenticação — são tokens de propósitos distintos.
    /// Nullable — só existe quando um reset foi solicitado e ainda não foi usado.
    /// [MaxLength(500)] → varchar(500) — suficiente para qualquer token gerado.
    /// </summary>
    [MaxLength(500)]
    public string? TokenRedefinicaoSenha { get; set; }

    /// <summary>
    /// Data/hora de expiração do token de redefinição.
    /// Nullable — null indica que não há token ativo no momento.
    /// O serviço deve checar se DateTime.UtcNow &lt; TokenRedefinicaoExpiracao antes de aceitar.
    /// </summary>
    public DateTime? TokenRedefinicaoExpiracao { get; set; }

    // ── Status e auditoria ────────────────────────────────────────

    /// <summary>
    /// Status da conta — Ativo (padrão) ou Inativo.
    /// Usado pelo serviço de login para bloquear contas inativas antes de validar a senha.
    /// Alterado pelo AdminController via PATCH /usuarios/{id}/status.
    /// </summary>
    public StatusGenerico UsuarioStatus { get; set; } = StatusGenerico.Ativo;

    /// <summary>
    /// Data de cadastro do usuário.
    /// Definida automaticamente pelo banco via HasDefaultValueSql("NOW()") no DbContext.
    /// Nunca alterada após a criação — campo imutável de auditoria.
    /// </summary>
    public DateTime DataCadastro { get; set; }

    /// <summary>
    /// Data da última alteração no registro — campo de auditoria.
    /// Nullable — null indica que o registro nunca foi alterado desde o cadastro.
    /// Deve ser atualizado para DateTime.UtcNow sempre que o registro for modificado.
    /// </summary>
    public DateTime? DataAlteracao { get; set; }

    /// <summary>
    /// Data de exclusão lógica (soft delete).
    /// Nullable — null indica que o usuário NÃO está excluído.
    /// Quando preenchida, o usuário deve ser filtrado das queries normais
    /// via .Where(u => u.DataExclusao == null).
    /// Hard delete disponível apenas no AdminController para casos específicos.
    /// </summary>
    public DateTime? DataExclusao { get; set; }
}
