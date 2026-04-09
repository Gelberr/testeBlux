namespace BluxApi.Servicos;

/// <summary>
/// Envelope de retorno padronizado para todos os serviços da aplicação.
/// Evita que os serviços lancem exceções para controlar fluxo de negócio —
/// em vez disso, retornam um objeto estruturado com Sucesso/Erro + dados.
///
/// Uso no controller:
///   if (!resultado.Sucesso) return BadRequest(resultado.Mensagem);
///   return Ok(resultado.Dados);
///
/// T = tipo do dado retornado em caso de sucesso (ex: AuthResponseDTO)
/// </summary>
public class ResultadoServico<T>
{
    /// <summary>
    /// Indica se a operação foi concluída com sucesso.
    /// true  → Dados estará preenchido
    /// false → Mensagem estará preenchido com a descrição do erro
    /// </summary>
    public bool Sucesso { get; set; }

    /// <summary>
    /// Descrição do erro quando Sucesso = false.
    /// Vazia quando a operação for bem-sucedida.
    /// </summary>
    public string Mensagem { get; set; } = string.Empty;

    /// <summary>
    /// Dados retornados quando Sucesso = true.
    /// Null quando a operação falhar.
    /// </summary>
    public T? Dados { get; set; }

    /// <summary>
    /// Total de registros (usado em listagens paginadas).
    /// Null quando não aplicável.
    /// </summary>
    public int? Total { get; set; }  // ← adiciona aqui

    // ── Métodos de fábrica estáticos ──────────────────────────────
    // Padrão Factory Method — criam instâncias pré-configuradas
    // sem precisar setar cada propriedade manualmente no serviço

    /// <summary>
    /// Cria um resultado de SUCESSO com os dados retornados.
    /// Mensagem fica vazia — não há erro para descrever.
    /// </summary>
    public static ResultadoServico<T> Ok(T dados) =>
        new() { Sucesso = true, Dados = dados };

    // ← nova sobrecarga para listagens paginadas
    public static ResultadoServico<T> Ok(T dados, int total) =>
        new() { Sucesso = true, Dados = dados, Total = total };


    /// <summary>
    /// Cria um resultado de ERRO com a mensagem descritiva.
    /// Dados fica null — não há objeto a retornar.
    /// </summary>
    public static ResultadoServico<T> Erro(string mensagem) =>
        new() { Sucesso = false, Mensagem = mensagem };
}
