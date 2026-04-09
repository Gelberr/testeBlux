using System.ComponentModel.DataAnnotations;

namespace BluxApi.DTOs;

/// <summary>
/// DTO de entrada para criação de uma nova categoria.
/// Usado no endpoint: POST /categorias
///
/// Responsabilidades deste DTO:
///   ✅ Validar campos obrigatórios
///   ✅ Validar tamanho do nome
///
/// Campos definidos pelo SISTEMA (não expostos neste DTO):
///   - CategoriaId     → gerado pelo banco (auto-increment)
///   - CategoriaStatus → definido como "Ativo" por padrão na criação
///   - DataCadastro    → DateTime.UtcNow no momento do registro
///
/// 💡 Nota de design — o DTO é intencionalmente enxuto:
///    Categoria é uma entidade simples de lookup (nome + status).
///    O status não é definido na criação — sempre começa "Ativo".
///    Alterar o status é responsabilidade de um endpoint dedicado:
///    PATCH /categorias/{id}/status
/// </summary>
public class CategoriaSolicitarDTO
{
    /// <summary>
    /// Nome da categoria (ex: "Informática", "Móveis", "Veículos").
    ///
    /// [Required]     → campo obrigatório — não aceita null nem string vazia
    /// [StringLength] → máximo 50 caracteres
    ///                  valor conservador — nomes de categoria tendem a ser curtos
    ///                  deve ser consistente com a coluna no banco:
    ///                  [Column(TypeName = "varchar(50)")]
    ///
    /// ⚠️ Falta inicialização: = string.Empty
    ///    Sem isso, gera warning CS8618 (propriedade não-nullable não inicializada)
    ///    Todos os outros DTOs já têm — padronizar aqui também
    ///
    /// No serviço: verificar duplicidade antes de salvar
    ///   _context.Categorias.AnyAsync(c => c.CategoriaNome == dto.CategoriaNome)
    ///   → retornar 409 Conflict se já existir
    ///
    /// 💡 Normalizar antes da comparação para evitar duplicatas por capitalização:
    ///    dto.CategoriaNome.Trim()
    ///    A comparação no banco já é case-insensitive por padrão no SQL Server/MySQL
    ///    mas o Trim() evita " Informática" != "Informática"
    /// </summary>
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(50, ErrorMessage = "O nome pode ter no máximo 50 caracteres.")]
    public string CategoriaNome { get; set; } = string.Empty; // ⚠️ adicionar = string.Empty
}
