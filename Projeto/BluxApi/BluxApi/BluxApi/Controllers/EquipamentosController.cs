using BluxApi.DTOs;
using BluxApi.Infraestrutura.Data_Context;
using BluxApi.Models_Domain.Entities;
using BluxApi.Models_Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BluxApi.Controllers;

/// <summary>
/// Controller responsável por gerenciar os equipamentos do sistema.
/// Fornece endpoints para consulta, cadastro, alteração e exclusão (soft delete).
/// Todos os endpoints exigem autenticação. Operações de escrita exigem perfil Admin.
/// </summary>
[Route("api/[controller]")]
[ApiController]
[Authorize] // Exige que o usuário esteja autenticado em todos os endpoints deste controller
public class EquipamentosController : ControllerBase
{
    // Instância do contexto do banco de dados injetada via construtor (Injeção de Dependência)
    private readonly BluxDbContext _bluxDbContext;
    private readonly EquipamentoExportService _exportService;

    /// <summary>
    /// Construtor — o ASP.NET injeta automaticamente o BluxDbContext
    /// registrado no Program.cs via AddDbContext.
    /// </summary>
    public EquipamentosController(BluxDbContext bluxDbContext, EquipamentoExportService exportService)
    {
        _bluxDbContext = bluxDbContext;
        _exportService = exportService;
    }

    // ══════════════════════════════════════════════════════════════
    // GET api/equipamentos
    // Retorna uma lista paginada de equipamentos com filtros opcionais.
    //
    // Parâmetros de query (todos opcionais):
    //   - categoriaId   : filtra por categoria específica
    //   - status        : filtra por status operacional (ex: Ativo, EmManutencao)
    //   - busca         : pesquisa por nome, tipo ou número de série
    //   - pagina        : número da página (padrão: 1)
    //   - tamanhoPagina : quantidade de registros por página (padrão: 10, máximo: 50)
    //
    // Exemplo de chamada:
    //   GET api/equipamentos?categoriaId=2&busca=notebook&pagina=1&tamanhoPagina=10
    // ══════════════════════════════════════════════════════════════

    /// <summary>
    /// Retorna uma lista paginada de equipamentos com filtros opcionais.
    /// </summary>
    [HttpGet]
    [EndpointName("ConsultarEquipamentos")]
    public async Task<ActionResult> GetEquipamentos(
        [FromQuery] int? categoriaId = null,
        [FromQuery] EquipamentoStatus? status = null,
        [FromQuery] string? busca = null,
        [FromQuery] int pagina = 1,
        [FromQuery] int tamanhoPagina = 10)
    {
        // Garante que o tamanho da página fique entre 1 e 50
        // Math.Clamp impede valores absurdos como tamanhoPagina=99999
        tamanhoPagina = Math.Clamp(tamanhoPagina, 1, 50);

        // Monta a query base:
        // - AsNoTracking() melhora a performance em consultas somente leitura,
        //   pois o EF Core não rastreia as entidades retornadas na memória
        // - Include() carrega a navegação Categoria junto com o Equipamento (JOIN)
        // - Where(DataExclusao == null) filtra apenas equipamentos não deletados (soft delete)
        IQueryable<Equipamento> queryEquipamentos = _bluxDbContext.Equipamentos
            .AsNoTracking()
            .Include(e => e.Categoria);

        // ── Filtros opcionais ──────────────────────────────────────

        // Filtro por categoria — só aplica se o parâmetro foi enviado na requisição
        // HasValue verifica se o nullable int? possui um valor (não é null)
        if (categoriaId.HasValue)
            queryEquipamentos = queryEquipamentos
                .Where(e => e.CategoriaId == categoriaId.Value);

        // Filtro por status operacional — só aplica se o parâmetro foi enviado
        // 🔥 CORREÇÃO: sem filtro de status → esconde Inativo por padrão
        if (status.HasValue)
            queryEquipamentos = queryEquipamentos
                .Where(e => e.EquipamentoStatus == status.Value);
        else
            queryEquipamentos = queryEquipamentos
                .Where(e => e.EquipamentoStatus != EquipamentoStatus.Inativo);

        // Filtro de busca por texto — pesquisa em três campos simultaneamente
        // IsNullOrWhiteSpace verifica se a string é null, vazia ou só espaços
        if (!string.IsNullOrWhiteSpace(busca))
            queryEquipamentos = queryEquipamentos.Where(e =>
                e.EquipamentoNome.Contains(busca) || // busca no nome
                e.EquipamentoTipo.Contains(busca) || // busca no tipo
                e.EquipamentoNumeroSerie.Contains(busca));  // busca no número de série

        // ── Paginação ─────────────────────────────────────────────

        // Conta o total de registros ANTES de paginar
        // Necessário para o front-end calcular o total de páginas
        var total = await queryEquipamentos.CountAsync();

        // Aplica ordenação e paginação, depois projeta para o DTO de resposta
        // Skip() pula os registros das páginas anteriores
        // Take() pega apenas a quantidade definida em tamanhoPagina
        // Select() projeta a entidade para o DTO — evita expor dados desnecessários
        var equipamentos = await queryEquipamentos
            .OrderBy(e => e.EquipamentoNome) // ordena alfabeticamente por nome
            .Skip((pagina - 1) * tamanhoPagina) // ex: página 3, tamanho 10 → pula 20 registros
            .Take(tamanhoPagina)                // pega apenas os próximos N registros
            .Select(e => new EquipamentoRespostaDTO
            {
                EquipamentoId = e.EquipamentoId,
                EquipamentoNome = e.EquipamentoNome,
                EquipamentoTipo = e.EquipamentoTipo,
                EquipamentoNumeroSerie = e.EquipamentoNumeroSerie,
                EquipamentoDataAquisicao = e.EquipamentoDataAquisicao,
                EquipamentoStatus = e.EquipamentoStatus.ToString(), // converte enum para string legível
                EquipamentoImagemUrl = e.EquipamentoImagemUrl,
                EquipamentoDataCadastro = e.EquipamentoDataCadastro,
                EquipamentoDataAlteracao = e.EquipamentoDataAlteracao,
                CategoriaId = e.CategoriaId,
                CategoriaNome = e.Categoria!.CategoriaNome // ! = garante ao compilador que não é null
            })
            .ToListAsync();

        // 200 OK com os dados paginados e metadados de paginação
        // O front-end usa total e totalPaginas para montar a navegação de páginas
        return Ok(new
        {
            total,                                                               // total de registros encontrados
            pagina,                                                              // página atual
            tamanhoPagina,                                                       // registros por página
            totalPaginas = (int)Math.Ceiling((double)total / tamanhoPagina),    // total de páginas calculado
            dados = equipamentos                                          // lista de equipamentos da página
        });
    }

    // ══════════════════════════════════════════════════════════════
    // GET api/equipamentos/{id}
    // Retorna um único equipamento pelo seu ID.
    // Equipamentos com DataExclusao preenchida (soft deleted) são ignorados.
    //
    // Exemplo de chamada:
    //   GET api/equipamentos/5
    // ══════════════════════════════════════════════════════════════

    /// <summary>
    /// Retorna um único equipamento ativo pelo ID.
    /// </summary>
    [HttpGet("{id:int}")] // {id:int} garante que só aceita inteiros na rota
    [EndpointName("ConsultarEquipamentoPorId")]
    public async Task<ActionResult<EquipamentoRespostaDTO>> GetEquipamento(int id)
    {
        // Busca o equipamento pelo ID, ignorando os soft-deletados
        // Select() projeta direto para o DTO sem carregar a entidade completa na memória
        var equipamento = await _bluxDbContext.Equipamentos
            .AsNoTracking()
            .Include(e => e.Categoria)
            .Where(e => e.EquipamentoId == id && e.EquipamentoDataExclusao == null)
            .Select(e => new EquipamentoRespostaDTO
            {
                EquipamentoId = e.EquipamentoId,
                EquipamentoNome = e.EquipamentoNome,
                EquipamentoTipo = e.EquipamentoTipo,
                EquipamentoNumeroSerie = e.EquipamentoNumeroSerie,
                EquipamentoDataAquisicao = e.EquipamentoDataAquisicao,
                EquipamentoStatus = e.EquipamentoStatus.ToString(),
                EquipamentoImagemUrl = e.EquipamentoImagemUrl,
                EquipamentoDataCadastro = e.EquipamentoDataCadastro,
                EquipamentoDataAlteracao = e.EquipamentoDataAlteracao,
                CategoriaId = e.CategoriaId,
                CategoriaNome = e.Categoria!.CategoriaNome
            })
            .FirstOrDefaultAsync(); // retorna null se não encontrar

        // 404 se não existir ou já tiver sido soft-deletado
        if (equipamento is null)
            return NotFound(new { mensagem = $"Equipamento com id {id} não encontrado." });

        // 200 OK com os dados do equipamento
        return Ok(equipamento);
    }

    // ══════════════════════════════════════════════════════════════
    // POST api/equipamentos
    // Cadastra um novo equipamento no sistema.
    // Requer perfil Admin.
    //
    // Validações realizadas:
    //   1. Categoria deve existir e estar ativa
    //   2. Número de série não pode estar em uso por outro equipamento ativo
    //
    // Retorna 201 Created com os dados do equipamento criado.
    // ══════════════════════════════════════════════════════════════

    /// <summary>
    /// Cadastra um novo equipamento.
    /// Restrito a usuários com perfil Admin.
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin")] // Sobrescreve o [Authorize] da classe — exige papel Admin
    [EndpointName("CadastrarEquipamento")]
    public async Task<ActionResult<EquipamentoRespostaDTO>> PostEquipamento(
        [FromBody] EquipamentoSolicitarDTO equipamentoSolicitarDTO) // [FromBody] lê os dados do corpo da requisição JSON
    {
        // ── Validação 1: Categoria ────────────────────────────────
        // Verifica se a categoria informada existe E está ativa
        // Impede vincular equipamentos a categorias inexistentes ou desativadas
        var categoriaExiste = await _bluxDbContext.Categorias
            .AnyAsync(c => c.CategoriaId == equipamentoSolicitarDTO.CategoriaId
                        && c.CategoriaStatus == StatusGenerico.Ativo);

        // 400 Bad Request — categoria inválida ou inativa
        if (!categoriaExiste)
            return BadRequest(new { mensagem = "Categoria não encontrada ou inativa." });

        // ── Validação 2: Número de Série ──────────────────────────
        // Verifica se já existe outro equipamento ativo com o mesmo número de série
        // Número de série é um identificador único físico do equipamento
        var serieEmUso = await _bluxDbContext.Equipamentos
            .AnyAsync(e => e.EquipamentoNumeroSerie == equipamentoSolicitarDTO.EquipamentoNumeroSerie
                        && e.EquipamentoDataExclusao == null); // ignora equipamentos soft-deletados

        // 409 Conflict — número de série já cadastrado
        if (serieEmUso)
            return Conflict(new { mensagem = "Já existe um equipamento com este número de série." });

        // ── Criação da entidade ───────────────────────────────────
        // Cria a entidade com os dados do DTO
        // Trim() remove espaços em branco no início e fim das strings
        // DataCadastro é definido aqui no servidor — nunca vem do cliente
        var equipamento = new Equipamento
        {
            EquipamentoNome = equipamentoSolicitarDTO.EquipamentoNome.Trim(),
            EquipamentoTipo = equipamentoSolicitarDTO.EquipamentoTipo.Trim(),
            EquipamentoNumeroSerie = equipamentoSolicitarDTO.EquipamentoNumeroSerie.Trim(),
            EquipamentoDataAquisicao = equipamentoSolicitarDTO.EquipamentoDataAquisicao,
            EquipamentoStatus = equipamentoSolicitarDTO.EquipamentoStatus,
            EquipamentoImagemUrl = equipamentoSolicitarDTO.EquipamentoImagemUrl?.Trim(), // ?. evita NullReferenceException
            CategoriaId = equipamentoSolicitarDTO.CategoriaId,
            EquipamentoDataCadastro = DateTime.UtcNow // registra o momento exato do cadastro em UTC
        };

        // Adiciona ao contexto e persiste no banco
        // Após SaveChanges, o EF Core preenche automaticamente o EquipamentoId gerado pelo banco
        _bluxDbContext.Equipamentos.Add(equipamento);
        await _bluxDbContext.SaveChangesAsync();

        // Após salvar, carrega a navegação Categoria para incluir o nome no response
        // Necessário porque ao criar a entidade, apenas o CategoriaId foi definido
        // Entry().Reference().LoadAsync() faz um SELECT separado para buscar a Categoria
        await _bluxDbContext.Entry(equipamento)
            .Reference(e => e.Categoria)
            .LoadAsync();

        // Monta o DTO de resposta com todos os dados
        // incluindo os gerados pelo banco (EquipamentoId, EquipamentoDataCadastro)
        var resposta = new EquipamentoRespostaDTO
        {
            EquipamentoId = equipamento.EquipamentoId,
            EquipamentoNome = equipamento.EquipamentoNome,
            EquipamentoTipo = equipamento.EquipamentoTipo,
            EquipamentoNumeroSerie = equipamento.EquipamentoNumeroSerie,
            EquipamentoDataAquisicao = equipamento.EquipamentoDataAquisicao,
            EquipamentoStatus = equipamento.EquipamentoStatus.ToString(),
            EquipamentoImagemUrl = equipamento.EquipamentoImagemUrl,
            EquipamentoDataCadastro = equipamento.EquipamentoDataCadastro,
            EquipamentoDataAlteracao = equipamento.EquipamentoDataAlteracao,
            CategoriaId = equipamento.CategoriaId,
            CategoriaNome = equipamento.Categoria!.CategoriaNome
        };

        // 201 Created com:
        // - Header Location apontando para GET api/equipamentos/{id}
        // - Body com os dados do equipamento criado
        return CreatedAtAction(nameof(GetEquipamento),
            new { id = equipamento.EquipamentoId }, resposta);
    }

    // ══════════════════════════════════════════════════════════════
    // PUT api/equipamentos/{id}
    // Atualiza todos os dados de um equipamento existente.
    // Requer perfil Admin.
    //
    // Validações realizadas:
    //   1. Equipamento deve existir e não estar soft-deletado
    //   2. Categoria deve existir e estar ativa
    //   3. Número de série não pode estar em uso por OUTRO equipamento ativo
    //
    // Exemplo de chamada:
    //   PUT api/equipamentos/5
    // ══════════════════════════════════════════════════════════════

    /// <summary>
    /// Atualiza os dados de um equipamento existente.
    /// Restrito a usuários com perfil Admin.
    /// </summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")] // Sobrescreve o [Authorize] da classe — exige papel Admin
    [EndpointName("AlterarEquipamento")]
    public async Task<ActionResult<EquipamentoRespostaDTO>> EquipamentoPut(
        int id, [FromBody] EquipamentoSolicitarDTO equipamentoSolicitarDTO)
    {
        // ── Validação 1: Equipamento existe ──────────────────────
        // Busca o equipamento ignorando soft-deletados
        // Não usa AsNoTracking() pois precisamos rastrear a entidade para atualizar
        var equipamento = await _bluxDbContext.Equipamentos
            .FirstOrDefaultAsync(e => e.EquipamentoId == id && e.EquipamentoDataExclusao == null);

        // 404 se não encontrar ou já estiver soft-deletado
        if (equipamento is null)
            return NotFound(new { mensagem = $"Equipamento com id {id} não encontrado." });

        // ── Validação 2: Categoria ────────────────────────────────
        // Verifica se a nova categoria (pode ser diferente da atual) existe e está ativa
        var categoriaExiste = await _bluxDbContext.Categorias
            .AnyAsync(c => c.CategoriaId == equipamentoSolicitarDTO.CategoriaId
                        && c.CategoriaStatus == StatusGenerico.Ativo);

        // 400 Bad Request — categoria inválida ou inativa
        if (!categoriaExiste)
            return BadRequest(new { mensagem = "Categoria não encontrada ou inativa." });

        // ── Validação 3: Número de Série ──────────────────────────
        // Verifica duplicidade de número de série
        // A condição e.EquipamentoId != id é essencial:
        // permite que o equipamento mantenha seu próprio número de série sem conflito
        var serieEmUso = await _bluxDbContext.Equipamentos
            .AnyAsync(e => e.EquipamentoNumeroSerie == equipamentoSolicitarDTO.EquipamentoNumeroSerie
                        && e.EquipamentoId != id  // ignora o próprio equipamento
                        && e.EquipamentoDataExclusao == null);         // ignora soft-deletados

        // 409 Conflict — número de série pertence a outro equipamento
        if (serieEmUso)
            return Conflict(new { mensagem = "Já existe um equipamento com este número de série." });

        // ── Atualização dos campos ────────────────────────────────
        // O EF Core detecta as mudanças automaticamente (change tracking)
        // e gera o UPDATE apenas para os campos alterados
        equipamento.EquipamentoNome = equipamentoSolicitarDTO.EquipamentoNome.Trim();
        equipamento.EquipamentoTipo = equipamentoSolicitarDTO.EquipamentoTipo.Trim();
        equipamento.EquipamentoNumeroSerie = equipamentoSolicitarDTO.EquipamentoNumeroSerie.Trim();
        equipamento.EquipamentoDataAquisicao = equipamentoSolicitarDTO.EquipamentoDataAquisicao;
        equipamento.EquipamentoStatus = equipamentoSolicitarDTO.EquipamentoStatus;
        equipamento.EquipamentoImagemUrl = equipamentoSolicitarDTO.EquipamentoImagemUrl?.Trim(); // ?. evita NullReferenceException
        equipamento.CategoriaId = equipamentoSolicitarDTO.CategoriaId;
        equipamento.EquipamentoDataAlteracao = DateTime.UtcNow; // registra o momento da última alteração em UTC

        // Persiste as alterações no banco
        await _bluxDbContext.SaveChangesAsync();

        // 200 OK com mensagem de confirmação
        return Ok(new { mensagem = "Equipamento atualizado com sucesso." });
    }

    // ══════════════════════════════════════════════════════════════
    // DELETE api/equipamentos/{id}
    // Realiza a exclusão lógica (soft delete) do equipamento.
    // Requer perfil Admin.
    //
    // Soft delete: o registro NÃO é removido do banco.
    // Em vez disso, DataExclusao é preenchida com a data/hora atual.
    // Isso preserva o histórico e permite auditoria futura.
    //
    // Exemplo de chamada:
    //   DELETE api/equipamentos/5
    // ══════════════════════════════════════════════════════════════

    /// <summary>
    /// Realiza a exclusão lógica (soft delete) de um equipamento.
    /// Restrito a usuários com perfil Admin.
    /// </summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")] // Sobrescreve o [Authorize] da classe — exige papel Admin
    [EndpointName("DeletarEquipamento")]
    public async Task<ActionResult> DeleteEquipamento(int id)
    {
        // Busca apenas equipamentos que ainda não foram soft-deletados
        // Se DataExclusao já está preenchida, o equipamento já foi "excluído"
        var equipamento = await _bluxDbContext.Equipamentos
            .FirstOrDefaultAsync(e => e.EquipamentoId == id && e.EquipamentoDataExclusao == null);

        // 404 se não encontrar ou já estiver soft-deletado
        if (equipamento is null)
            return NotFound(new { mensagem = $"Equipamento com id {id} não encontrado." });

        // ── Soft Delete ───────────────────────────────────────────
        // Não remove o registro — apenas marca como excluído logicamente
        // O registro permanece no banco para fins de histórico e auditoria
        equipamento.EquipamentoStatus = EquipamentoStatus.Inativo; // marca operacionalmente como inativo
        equipamento.EquipamentoDataExclusao = DateTime.UtcNow;           // marca como "excluído" logicamente
        //equipamento.EquipamentoDataAlteracao = DateTime.UtcNow;           // registra quando ocorreu a alteração

        // Persiste as alterações no banco
        await _bluxDbContext.SaveChangesAsync();

        // 200 OK com mensagem de confirmação
        return Ok(new { mensagem = "Equipamento excluído com sucesso." });
    }

    [HttpPut("{id:int}/Ativar")]
    [Authorize(Roles = "Admin")] // Sobrescreve o [Authorize] da classe — exige papel Admin
    [EndpointName("AtivarEquipamento")]
    public async Task<ActionResult> AtivarEquipamento(int id)
    {
        // Busca apenas equipamentos que ainda não foram soft-deletados
        // Se DataExclusao já está preenchida, o equipamento já foi "excluído"
        var equipamento = await _bluxDbContext.Equipamentos
            .FirstOrDefaultAsync(e => e.EquipamentoId == id && e.EquipamentoDataExclusao != null);

        // 404 se não encontrar ou já estiver soft-deletado
        if (equipamento is null)
            return NotFound(new { mensagem = $"Equipamento com id {id} não encontrado." });

        // ── Soft Delete ───────────────────────────────────────────
        // Não remove o registro — apenas marca como excluído logicamente
        // O registro permanece no banco para fins de histórico e auditoria
        equipamento.EquipamentoStatus = EquipamentoStatus.Ativo; // marca operacionalmente como ativo
        equipamento.EquipamentoDataExclusao = null;           // marca como "ativo" logicamente
        equipamento.EquipamentoDataAlteracao = DateTime.UtcNow;           // registra quando ocorreu a alteração

        // Persiste as alterações no banco
        await _bluxDbContext.SaveChangesAsync();

        // 200 OK com mensagem de confirmação
        return Ok(new { mensagem = "Equipamento ativado com sucesso." });
    }

    [HttpPut("{id:int}/Manutencao")]
    [Authorize(Roles = "Admin")] // Sobrescreve o [Authorize] da classe — exige papel Admin
    [EndpointName("ManutencaoEquipamento")]
    public async Task<ActionResult> ManutencaoEquipamento(int id)
    {
        // Busca apenas equipamentos que ainda não foram soft-deletados
        // Se DataExclusao já está preenchida, o equipamento já foi "excluído"
        var equipamento = await _bluxDbContext.Equipamentos
            .FirstOrDefaultAsync(e => e.EquipamentoId == id);

        // 404 se não encontrar ou já estiver soft-deletado
        if (equipamento is null)
            return NotFound(new { mensagem = $"Equipamento com id {id} não encontrado." });

        // ── Soft Delete ───────────────────────────────────────────
        // Não remove o registro — apenas marca como excluído logicamente
        // O registro permanece no banco para fins de histórico e auditoria
        equipamento.EquipamentoStatus = EquipamentoStatus.Manutencao; // marca operacionalmente como em manutenção
        equipamento.EquipamentoDataAlteracao = DateTime.UtcNow;           // registra quando ocorreu a alteração

        // Persiste as alterações no banco
        await _bluxDbContext.SaveChangesAsync();

        // 200 OK com mensagem de confirmação
        return Ok(new { mensagem = "Equipamento enviado para manutenção com sucesso." });
    }


    // No EquipamentosController.cs — adicione este endpoint
    [HttpGet("exportar")]
    public async Task<IActionResult> Exportar(
        [FromQuery] string formato = "csv",
        [FromQuery] EquipamentoStatus? status = null,
        [FromQuery] int? categoriaId = null,
        [FromQuery] string? busca = null)
    {
        try
        {

            // Mesma query base do GET principal
            IQueryable<Equipamento> query = _bluxDbContext.Equipamentos
                .AsNoTracking()
                .Include(e => e.Categoria);

            // Filtro de status (mesmo que o GET)
            if (status.HasValue && status.Value == EquipamentoStatus.Inativo)
                query = query.Where(e => e.EquipamentoDataExclusao != null);
            else if (status.HasValue)
                query = query.Where(e => e.EquipamentoDataExclusao == null && e.EquipamentoStatus == status.Value);
            else
                query = query.Where(e => e.EquipamentoDataExclusao == null);

            // Filtro de categoria
            if (categoriaId.HasValue)
                query = query.Where(e => e.CategoriaId == categoriaId.Value);

            // Filtro de busca
            if (!string.IsNullOrEmpty(busca))
                query = query.Where(e => e.EquipamentoNome.Contains(busca) || e.EquipamentoNumeroSerie.Contains(busca));

            var equipamentos = await query.ToListAsync();

            // Gera o arquivo
            if (formato.ToLower() == "pdf")
            {
                var pdf = _exportService.GerarPdf(equipamentos);
                return File(pdf, "application/pdf", $"equipamentos_{DateTime.Now:yyyyMMdd}.pdf");
            }
            else
            {
                var csv = _exportService.GerarCsv(equipamentos);
                return File(csv, "text/csv", $"equipamentos_{DateTime.Now:yyyyMMdd}.csv");
            }
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                mensagem = ex.Message,
                detalhe = ex.InnerException?.Message,
                stackTrace = ex.StackTrace
            });
        }

    }

}
