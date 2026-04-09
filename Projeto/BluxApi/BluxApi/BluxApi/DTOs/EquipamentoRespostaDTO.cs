namespace BluxApi.DTOs;

/// <summary>
/// DTO de saída para retorno de dados de um equipamento.
/// Usado nas respostas dos endpoints:
///   GET    /equipamentos          → IEnumerable<EquipamentoRespostaDTO>
///   GET    /equipamentos/{id}     → EquipamentoRespostaDTO
///   POST   /equipamentos          → EquipamentoRespostaDTO  (201 Created)
///   PUT    /equipamentos/{id}     → EquipamentoRespostaDTO  (200 OK)
///
/// Responsabilidades deste DTO:
///   ✅ Expor apenas os dados que o cliente precisa ver
///   ✅ Nunca expor dados sensíveis (hash de senha, tokens, etc.)
///   ✅ Formatar/traduzir dados da entidade para o contrato da API
///
/// Diferença entre entidade e DTO:
///   Entidade Equipamento → mapeada para o banco (EF Core)
///   EquipamentoRespostaDTO → contrato público da API (o que o cliente recebe)
///   As duas evoluem independentemente — nunca retornar a entidade diretamente
///
/// ⚠️ Dados que NÃO estão neste DTO (intencionalmente omitidos):
///   - UsuarioId → não expor chave estrangeira do dono (segurança)
///   - Campos internos de auditoria (ex: tokens, flags internas)
/// </summary>
public class EquipamentoRespostaDTO
{
    /// <summary>
    /// Identificador único do equipamento gerado pelo banco.
    /// Usado pelo cliente para operações futuras:
    ///   GET    /equipamentos/{EquipamentoId}
    ///   PUT    /equipamentos/{EquipamentoId}
    ///   DELETE /equipamentos/{EquipamentoId}
    /// </summary>
    public int EquipamentoId { get; set; }

    /// <summary>
    /// Nome do equipamento.
    /// Copiado diretamente da entidade — sem transformação.
    /// = string.Empty → garante que a propriedade nunca será null na resposta JSON
    /// </summary>
    public string EquipamentoNome { get; set; } = string.Empty;

    /// <summary>
    /// Tipo do equipamento (ex: "Notebook", "Monitor", "Impressora").
    /// Copiado diretamente da entidade — sem transformação.
    /// = string.Empty → nunca null na resposta JSON
    /// </summary>
    public string EquipamentoTipo { get; set; } = string.Empty;

    /// <summary>
    /// Número de série do equipamento.
    /// Copiado diretamente da entidade — sem transformação.
    ///
    /// 💡 Retornar o número de série no response é intencional:
    ///    permite ao cliente confirmar o dado cadastrado.
    ///    Se houver restrição de segurança (ex: ocultar parcialmente),
    ///    aplicar a máscara aqui no mapeamento: "****" + serial.Last(4)
    /// </summary>
    public string EquipamentoNumeroSerie { get; set; } = string.Empty;

    /// <summary>
    /// Data em que o equipamento foi adquirido.
    ///
    /// ⚠️ Retornado como DateTime — o cliente receberá no formato ISO 8601:
    ///    "2024-03-15T00:00:00"
    ///
    /// 💡 Se quiser retornar apenas a data (sem hora), use DateOnly:
    ///    public DateOnly EquipamentoDataAquisicao { get; set; }
    ///    Resultado JSON: "2024-03-15" (mais limpo para datas sem hora relevante)
    ///
    ///    Ou formatar via JsonSerializer no Program.cs:
    ///    options.JsonSerializerOptions.Converters.Add(new DateOnlyJsonConverter())
    /// </summary>
    public DateTime? EquipamentoDataAquisicao { get; set; }

    /// <summary>
    /// Status do equipamento serializado como STRING — não como int.
    ///
    /// ✅ Decisão de design correta:
    ///    Entidade armazena: EquipamentoStatus (enum → int no banco)
    ///    DTO retorna:       string (legível para o cliente)
    ///
    ///    No mapeamento:
    ///    dto.EquipamentoStatus = equipamento.EquipamentoStatus.ToString()
    ///    → retorna "Ativo", "Inativo", "EmManutencao" em vez de 0, 1, 2
    ///
    /// 💡 Alternativa com [JsonConverter] no Program.cs para serializar
    ///    enums como string em toda a API:
    ///    options.JsonSerializerOptions.Converters
    ///           .Add(new JsonStringEnumConverter())
    ///    Com isso, poderia manter o tipo como enum no DTO
    ///    e a serialização cuidaria da conversão automaticamente
    /// </summary>
    public string EquipamentoStatus { get; set; } = string.Empty;

    /// <summary>
    /// URL da imagem do equipamento — campo opcional.
    ///
    /// "?" → nullable: pode ser null na resposta JSON se não informado.
    ///       O cliente deve tratar null (ex: exibir imagem padrão)
    ///
    /// JSON quando preenchido: "equipamentoImagemUrl": "https://..."
    /// JSON quando ausente:    "equipamentoImagemUrl": null
    /// </summary>
    public string? EquipamentoImagemUrl { get; set; }

    /// <summary>
    /// Data e hora em que o equipamento foi cadastrado no sistema.
    /// Definida pelo servidor no momento do POST — nunca pelo cliente.
    ///
    /// ⚠️ Sempre usar DateTime.UtcNow no serviço ao criar o equipamento
    ///    para consistência independente do fuso do servidor
    ///
    /// Retornado ao cliente para:
    ///   - Exibir "cadastrado em"
    ///   - Ordenação por data de cadastro
    ///   - Auditoria básica
    /// </summary>
    public DateTime? EquipamentoDataCadastro { get; set; }

    /// <summary>
    /// Data e hora da última alteração do equipamento.
    ///
    /// "?" → nullable: null quando o equipamento nunca foi alterado após o cadastro
    ///
    /// JSON quando alterado:     "equipamentoDataAlteracao": "2024-06-10T14:32:00"
    /// JSON quando não alterado: "equipamentoDataAlteracao": null
    ///
    /// No serviço (PUT/PATCH):
    ///   equipamento.EquipamentoDataAlteracao = DateTime.UtcNow
    /// </summary>
    public DateTime? EquipamentoDataAlteracao { get; set; }

    /// <summary>
    /// ID da categoria do equipamento.
    ///
    /// 💡 Retornar CategoriaId junto com CategoriaNome permite ao cliente:
    ///    - Exibir o nome sem fazer outra requisição
    ///    - Usar o ID para filtros/navegação futura
    ///    ex: GET /equipamentos?categoriaId=3
    /// </summary>
    public int? CategoriaId { get; set; }

    /// <summary>
    /// Nome da categoria — obtido via JOIN/Include no serviço.
    ///
    /// ✅ Decisão de design correta: desnormalizar o nome no response
    ///    evita que o cliente precise fazer uma segunda requisição
    ///    GET /categorias/{id} apenas para exibir o nome
    ///
    /// No repositório/serviço:
    ///   _context.Equipamentos
    ///           .Include(e => e.Categoria)  ← EF Core faz o JOIN
    ///           .FirstOrDefaultAsync(e => e.EquipamentoId == id)
    ///
    ///   dto.CategoriaNome = equipamento.Categoria.CategoriaNome
    /// </summary>
    public string CategoriaNome { get; set; } = string.Empty;
}
