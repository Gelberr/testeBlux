using BluxApi.Models_Domain.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BluxApi.Models_Domain.Entities;

/// <summary>
/// Representa um equipamento físico cadastrado no sistema.
/// Mapeada para a tabela "Equipamentos" no banco de dados.
/// Relacionamento: muitos Equipamentos pertencem a uma Categoria (N:1).
/// Suporta soft delete via EquipamentoDataExclusao.
/// </summary>
[Table("Equipamentos")] // nome explícito — evita pluralização automática inconsistente do EF
public class Equipamento
{
    /// <summary>
    /// Chave primária — gerada automaticamente pelo banco (identity/auto_increment).
    /// </summary>
    [Key]
    public int EquipamentoId { get; set; }

    // ── Dados de identificação ────────────────────────────────────

    /// <summary>
    /// Nome do equipamento (ex: "Notebook Dell XPS 15").
    /// [Required]     → NOT NULL no banco + validação de modelo
    /// [StringLength] → varchar(100) no MySQL via migration
    /// </summary>
    [Required]
    [StringLength(100)]
    public string EquipamentoNome { get; set; } = string.Empty;

    /// <summary>
    /// Tipo/categoria técnica do equipamento (ex: "Notebook", "Impressora").
    /// Complementa a Categoria — pode ser mais granular.
    /// [StringLength] → varchar(100) no MySQL via migration
    /// </summary>
    [Required]
    [StringLength(100)]
    public string EquipamentoTipo { get; set; } = string.Empty;

    /// <summary>
    /// Número de série físico do equipamento — identificador único do fabricante.
    /// Idealmente deve ser único no banco — considere adicionar
    /// .HasIndex(e => e.EquipamentoNumeroSerie).IsUnique() no DbContext.
    /// [StringLength] → varchar(100) no MySQL via migration
    /// </summary>
    [Required]
    [StringLength(100)]
    public string EquipamentoNumeroSerie { get; set; } = string.Empty;

    // ── Datas operacionais ────────────────────────────────────────

    /// <summary>
    /// Data em que o equipamento foi adquirido pela empresa.
    /// Informada pelo usuário no cadastro — não gerada automaticamente.
    /// </summary>
    public DateTime? EquipamentoDataAquisicao { get; set; }

    // ── Status ────────────────────────────────────────────────────

    /// <summary>
    /// Status operacional do equipamento.
    /// Usa o enum EquipamentoStatus — valores como Ativo, EmManutencao, Inativo, etc.
    /// Diferente de StatusGenerico pois equipamentos têm estados mais específicos.
    /// </summary>
    public EquipamentoStatus? EquipamentoStatus { get; set; }

    // ── Mídia ─────────────────────────────────────────────────────

    /// <summary>
    /// URL da imagem do equipamento (foto ou ilustração).
    /// Nullable — o equipamento pode ser cadastrado sem imagem.
    /// Armazena apenas a URL — a imagem em si fica em um storage externo (ex: S3, Azure Blob).
    /// [StringLength(500)] → varchar(500) — suficiente para qualquer URL
    /// </summary>
    [StringLength(500)]
    public string? EquipamentoImagemUrl { get; set; }

    // ── Auditoria ─────────────────────────────────────────────────

    /// <summary>
    /// Data de cadastro do equipamento no sistema.
    /// Inicializada com DateTime.UtcNow na criação da entidade (nível de aplicação).
    /// Considere mover para HasDefaultValueSql("NOW()") no DbContext
    /// para consistência com o padrão de DataCadastro do Usuario.
    /// </summary>
    public DateTime? EquipamentoDataCadastro { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Data da última alteração no registro — campo de auditoria.
    /// Nullable — null indica que nunca foi alterado desde o cadastro.
    /// Deve ser atualizado para DateTime.UtcNow sempre que o registro for modificado.
    /// </summary>
    public DateTime? EquipamentoDataAlteracao { get; set; }

    /// <summary>
    /// Data de exclusão lógica (soft delete).
    /// Nullable — null indica que o equipamento NÃO está excluído.
    /// Queries normais devem filtrar via .Where(e => e.EquipamentoDataExclusao == null).
    /// Preserva histórico de manutenções e movimentações vinculadas ao equipamento.
    /// </summary>
    public DateTime? EquipamentoDataExclusao { get; set; }

    // ── Relacionamento com Categoria (N:1) ────────────────────────
    // Um equipamento pertence a exatamente uma categoria.
    // CategoriaId é a Foreign Key — armazenada na tabela Equipamentos.
    // Categoria é a propriedade de navegação — preenchida via .Include() na query.

    /// <summary>
    /// Chave estrangeira para a tabela Categorias.
    /// NOT NULL — todo equipamento deve ter uma categoria.
    /// </summary>
    public int? CategoriaId { get; set; }

    /// <summary>
    /// Propriedade de navegação para a Categoria pai.
    /// Nullable — nem sempre carregada (depende de .Include() na query).
    /// [ForeignKey] vincula explicitamente esta propriedade à FK CategoriaId.
    /// </summary>
    [ForeignKey(nameof(CategoriaId))] // nameof evita string hardcoded — refactor-safe
    public Categoria? Categoria { get; set; }
}
