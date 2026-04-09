namespace BluxApi.DTOs;

/// <summary>
/// DTO de saída para retorno de dados de uma categoria.
/// Usado nas respostas dos endpoints:
///   GET    /categorias          → IEnumerable<CategoriaRespostaDTO>
///   GET    /categorias/{id}     → CategoriaRespostaDTO
///   POST   /categorias          → CategoriaRespostaDTO  (201 Created)
///   PUT    /categorias/{id}     → CategoriaRespostaDTO  (200 OK)
///
/// ✅ Boas decisões de design:
///   - CategoriaStatus como string (não int/enum) → legível para o cliente
///   - TotalEquipamentos calculado → evita segunda requisição do cliente
///   - Todas as strings inicializadas com = string.Empty → nunca null no JSON
/// </summary>
public class CategoriaRespostaDTO
{
    /// <summary>
    /// Identificador único da categoria gerado pelo banco.
    /// Usado pelo cliente para operações futuras:
    ///   GET    /categorias/{CategoriaId}
    ///   PUT    /categorias/{CategoriaId}
    ///   DELETE /categorias/{CategoriaId}
    ///   GET    /equipamentos?categoriaId={CategoriaId}
    /// </summary>
    public int CategoriaId { get; set; }

    /// <summary>
    /// Nome da categoria.
    /// Copiado diretamente da entidade — sem transformação.
    /// = string.Empty → nunca null na resposta JSON
    /// </summary>
    public string CategoriaNome { get; set; } = string.Empty;

    /// <summary>
    /// Status da categoria serializado como STRING.
    ///
    /// ✅ Mesma decisão do EquipamentoRespostaDTO — enum → string no response
    ///    Entidade armazena: CategoriaStatus (enum → int no banco)
    ///    DTO retorna:       string legível ("Ativo", "Inativo")
    ///
    ///    No mapeamento:
    ///    dto.CategoriaStatus = categoria.CategoriaStatus.ToString()
    ///
    /// 💡 Alternativa global no Program.cs (evita conversão manual em cada mapeamento):
    ///    options.JsonSerializerOptions.Converters
    ///           .Add(new JsonStringEnumConverter())
    /// </summary>
    public string CategoriaStatus { get; set; } = string.Empty;

    /// <summary>
    /// Total de equipamentos vinculados a esta categoria.
    ///
    /// ✅ Campo calculado — não existe na entidade Categoria
    ///    Evita que o cliente precise fazer:
    ///      GET /categorias/{id}            → buscar categoria
    ///      GET /equipamentos?categoriaId=3 → contar equipamentos
    ///
    /// No serviço — duas abordagens possíveis:
    ///
    ///   Opção A — COUNT via LINQ (uma query só, mais eficiente):
    ///   dto.TotalEquipamentos = await _context.Equipamentos
    ///       .CountAsync(e => e.CategoriaId == categoria.CategoriaId);
    ///
    ///   Opção B — COUNT via navegação com Include (se já carregou os equipamentos):
    ///   dto.TotalEquipamentos = categoria.Equipamentos?.Count ?? 0;
    ///   ⚠️ Opção B carrega todos os equipamentos na memória só para contar
    ///      Preferir Opção A para listas grandes
    ///
    /// 💡 Em um GET /categorias (lista completa), considerar uma query otimizada:
    ///    _context.Categorias
    ///            .Select(c => new CategoriaRespostaDTO
    ///            {
    ///                CategoriaId       = c.CategoriaId,
    ///                CategoriaNome     = c.CategoriaNome,
    ///                CategoriaStatus   = c.CategoriaStatus.ToString(),
    ///                TotalEquipamentos = c.Equipamentos.Count  // EF traduz para COUNT no SQL
    ///            })
    ///            .ToListAsync()
    ///    → Uma única query com COUNT agregado — muito mais eficiente
    /// </summary>
    public int TotalEquipamentos { get; set; }
}
