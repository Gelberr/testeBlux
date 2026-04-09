using BluxApi.Models_Domain.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BluxApi.Models_Domain.Entities;

/// <summary>
/// Representa uma categoria de equipamentos no sistema.
/// Mapeada para a tabela "Categorias" no banco de dados.
/// Relacionamento: uma Categoria possui muitos Equipamentos (1:N).
/// </summary>
[Table("Categorias")] // nome explícito da tabela — evita pluralização automática inconsistente do EF
public class Categoria
{
    /// <summary>
    /// Chave primária — gerada automaticamente pelo banco (identity/auto_increment).
    /// </summary>
    [Key]
    public int CategoriaId { get; set; }

    /// <summary>
    /// Nome da categoria — obrigatório, máximo 50 caracteres.
    /// [Required] garante NOT NULL no banco e validação no modelo.
    /// [StringLength] gera varchar(50) no MySQL via EF Core migrations.
    /// </summary>
    [Required]
    [StringLength(50)]
    public string CategoriaNome { get; set; } = string.Empty;

    /// <summary>
    /// Status da categoria — Ativo ou Inativo (soft delete).
    /// Inicializado como Ativo por padrão para toda nova categoria.
    /// </summary>
    public StatusGenerico CategoriaStatus { get; set; } = StatusGenerico.Ativo;

    // ── Navegação ─────────────────────────────────────────────────
    // Propriedade de navegação para o relacionamento 1:N com Equipamento.
    // ICollection<T> é a interface recomendada — não vincula a uma implementação específica.
    // Nullable (?) porque uma categoria pode existir sem equipamentos cadastrados ainda.
    // O EF Core preenche automaticamente esta coleção quando Include() é usado na query.

    /// <summary>
    /// Coleção de equipamentos pertencentes a esta categoria.
    /// Relacionamento 1:N — uma categoria possui vários equipamentos.
    /// Carregada via .Include(c => c.Equipamentos) quando necessário.
    /// </summary>
    public ICollection<Equipamento>? Equipamentos { get; set; }
}
