using BluxApi.Models_Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace BluxApi.DTOs;

/// <summary>
/// DTO de entrada para solicitação de cadastro de um novo equipamento.
/// Usado no endpoint: POST /equipamentos
///
/// Responsabilidades deste DTO:
///   ✅ Validar campos obrigatórios
///   ✅ Validar tamanhos de string
///   ✅ Garantir que a data de aquisição não é futura
///   ✅ Aceitar apenas valores válidos do enum EquipamentoStatus
///
/// Campos definidos pelo SISTEMA (não expostos neste DTO):
///   - EquipamentoId        → gerado pelo banco (auto-increment / guid)
///   - DataCadastro         → DateTime.UtcNow no momento do registro
///   - UsuarioId            → extraído do JWT (claim NameIdentifier)
///
/// ⚠️ UsuarioId nunca deve vir do body da requisição
///    → sempre extraído do token autenticado no Controller/Serviço
/// </summary>
public class EquipamentoSolicitarDTO
{
    /// <summary>
    /// Nome do equipamento.
    ///
    /// [Required]     → campo obrigatório — não aceita null nem string vazia
    /// [StringLength] → máximo 100 caracteres
    ///                  consistente com a coluna da entidade no banco
    ///
    /// ⚠️ Inicializar com = string.Empty para evitar warning CS8618
    ///    (propriedade não-nullable não inicializada)
    ///    ex: public string EquipamentoNome { get; set; } = string.Empty;
    /// </summary>
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(100, ErrorMessage = "O nome pode ter no máximo 100 caracteres.")]
    public string EquipamentoNome { get; set; } = string.Empty; // ⚠️ adicionar = string.Empty

    /// <summary>
    /// Tipo do equipamento (ex: "Notebook", "Impressora", "Monitor").
    /// Campo livre — considere tornar um enum ou tabela de tipos
    /// se quiser padronizar os valores aceitos no futuro.
    ///
    /// [Required]     → campo obrigatório
    /// [StringLength] → máximo 100 caracteres
    ///
    /// ⚠️ Inicializar com = string.Empty (mesmo motivo acima)
    /// </summary>
    [Required(ErrorMessage = "O tipo é obrigatório.")]
    [StringLength(100, ErrorMessage = "O tipo pode ter no máximo 100 caracteres.")]
    public string EquipamentoTipo { get; set; } = string.Empty; // ⚠️ adicionar = string.Empty

    /// <summary>
    /// Número de série do equipamento — deve ser único no banco.
    ///
    /// [Required]     → campo obrigatório
    /// [StringLength] → máximo 100 caracteres
    ///
    /// No serviço: verificar duplicidade antes de salvar
    ///   _context.Equipamentos.AnyAsync(e => e.EquipamentoNumeroSerie == dto.EquipamentoNumeroSerie)
    ///   → retornar 409 Conflict se já existir
    ///
    /// ⚠️ Inicializar com = string.Empty (mesmo motivo acima)
    /// </summary>
    [Required(ErrorMessage = "O número de série é obrigatório.")]
    [StringLength(100, ErrorMessage = "O número de série pode ter no máximo 100 caracteres.")]
    public string EquipamentoNumeroSerie { get; set; } = string.Empty; // ⚠️ adicionar = string.Empty

    /// <summary>
    /// Data em que o equipamento foi adquirido.
    ///
    /// [Required]          → campo obrigatório
    ///                       ⚠️ [Required] em DateTime (value type) não funciona como esperado
    ///                          Use DateTime? (nullable) para o [Required] ter efeito real
    ///                          Com DateTime não-nullable, o valor padrão é 01/01/0001
    ///                          e o [Required] não rejeita — passa silenciosamente
    ///
    /// [DataType(Date)]    → hint para serialização/UI — não valida o formato
    ///                       não impede datas inválidas de chegarem ao servidor
    ///
    /// [CustomValidation]  → chama ValidarDataAquisicao para rejeitar datas futuras
    ///                       executado APÓS [Required] e [DataType]
    /// </summary>
    [Required(ErrorMessage = "A data de aquisição é obrigatória.")]
    [DataType(DataType.Date)]
    [CustomValidation(typeof(EquipamentoSolicitarDTO), nameof(ValidarDataAquisicao))]
    public DateTime? EquipamentoDataAquisicao { get; set; } // ⚠️ usar DateTime? para [Required] funcionar

    /// <summary>
    /// Valida que a data de aquisição não é futura.
    /// Executado automaticamente pelo pipeline de validação do ModelState.
    ///
    /// ⚠️ Usar DateTime.UtcNow como referência é correto — consistente
    ///    com o servidor. Se o cliente enviar horário local, pode haver
    ///    divergência de fuso. Considere documentar que o cliente deve
    ///    enviar a data no formato ISO 8601 (ex: "2024-03-15").
    ///    Para validação apenas de DATA (sem hora), comparar só a parte
    ///    da data evita falsos positivos por fuso horário:
    ///
    ///    if (data.Date > DateTime.UtcNow.Date)
    ///        return new ValidationResult("A data de aquisição não pode ser no futuro.");
    /// </summary>
    public static ValidationResult? ValidarDataAquisicao(DateTime data, ValidationContext context)
    {
        // ✅ Comparar apenas a parte da data — ignora hora/fuso
        if (data.Date > DateTime.UtcNow.Date)
            return new ValidationResult("A data de aquisição não pode ser no futuro.");

        // ✅ Rejeitar datas absurdamente antigas — ajuste o ano conforme o domínio
        if (data.Year < 1990)
            return new ValidationResult("A data de aquisição é inválida.");

        return ValidationResult.Success;
    }

    /// <summary>
    /// Status atual do equipamento (enum EquipamentoStatus).
    /// Ex: Ativo, Inativo, EmManutencao, Descartado
    ///
    /// [Required] → campo obrigatório
    ///              ⚠️ igual ao DateTime, [Required] em enum (value type)
    ///                 não rejeita o valor padrão (0) automaticamente
    ///                 Se o cliente não enviar, o valor será (EquipamentoStatus)0
    ///                 sem erro de validação
    ///
    ///              ✅ Solução: usar enum? (nullable) + [Required]
    ///              ✅ Ou: validar no serviço se o valor é um membro válido do enum:
    ///                 Enum.IsDefined(typeof(EquipamentoStatus), dto.EquipamentoStatus)
    /// </summary>
    [Required(ErrorMessage = "O status é obrigatório.")]
    public EquipamentoStatus? EquipamentoStatus { get; set; } // ⚠️ usar enum? para [Required] funcionar

    /// <summary>
    /// URL da imagem do equipamento — campo opcional.
    ///
    /// [StringLength] → máximo 500 caracteres
    ///
    /// O "?" indica que o campo é nullable — cliente pode omitir ou enviar null.
    ///
    /// 💡 Considere adicionar [Url] para validar o formato da URL:
    ///    [Url(ErrorMessage = "A URL da imagem é inválida.")]
    ///    Rejeita strings que não sejam URLs válidas (http:// ou https://)
    /// </summary>
    [StringLength(500, ErrorMessage = "A URL da imagem pode ter no máximo 500 caracteres.")]
    //[Url(ErrorMessage = "A URL da imagem é inválida.")] // 💡 considere adicionar
    public string? EquipamentoImagemUrl { get; set; }

    /// <summary>
    /// ID da categoria à qual o equipamento pertence.
    /// Chave estrangeira para a entidade Categoria.
    ///
    /// [Required] → campo obrigatório
    ///              ⚠️ mesmo problema: int não-nullable com [Required]
    ///                 o valor padrão 0 passa pela validação sem erro
    ///
    ///              ✅ Solução: usar int? (nullable) + [Required]
    ///
    /// No serviço: verificar se a categoria existe antes de salvar
    ///   _context.Categorias.AnyAsync(c => c.CategoriaId == dto.CategoriaId)
    ///   → retornar 404 Not Found se não existir
    ///
    /// 💡 [Range(1, int.MaxValue)] garante que o valor não seja 0 ou negativo,
    ///    complementando o [Required] mesmo sem usar int?
    /// </summary>
    [Required(ErrorMessage = "A categoria é obrigatória.")]
    [Range(1, int.MaxValue, ErrorMessage = "A categoria é inválida.")] // 💡 considere adicionar
    public int? CategoriaId { get; set; } // ⚠️ usar int? para [Required] funcionar
}
