using BluxApi.DTOs;
using BluxApi.Infraestrutura.Data_Context;
using BluxApi.Models_Domain.Entities;
using BluxApi.Models_Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BluxApi.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize] // Todos os endpoints exigem autenticação por padrão
public class CategoriasController : ControllerBase
{
    private readonly BluxDbContext _bluxDbContext;

    public CategoriasController(BluxDbContext context)
    {
        _bluxDbContext = context;
    }

    // ─────────────────────────────────────────
    // GET api/categorias
    // ─────────────────────────────────────────

    /// <summary>
    /// Retorna todas as categorias ativas, ordenadas por nome.
    /// </summary>
    [HttpGet]
    [EndpointName("ConsultarCategorias")]
    public async Task<ActionResult<IEnumerable<CategoriaRespostaDTO>>> GetCategorias()
    {
        var categorias = await _bluxDbContext.Categorias
            .AsNoTracking() // Melhora performance — dados somente leitura, sem rastreamento do EF
            //.Where(c => c.CategoriaStatus == StatusGenerico.Ativo) // Filtra apenas categorias ativas (soft delete)
            .Select(c => new CategoriaRespostaDTO
            {
                CategoriaId = c.CategoriaId,
                CategoriaNome = c.CategoriaNome,
                // Converte o enum para string legível (ex: "Ativo", "Inativo")
                CategoriaStatus = c.CategoriaStatus.ToString(),
                // Conta apenas equipamentos não deletados (soft delete)
                TotalEquipamentos = c.Equipamentos!.Count(e => e.EquipamentoDataExclusao == null)
            })
            .OrderBy(c => c.CategoriaNome) // Ordena alfabeticamente
            .ToListAsync();

        // 200 com lista vazia — lista vazia não é erro
        return Ok(categorias);
    }

    // ─────────────────────────────────────────
    // GET api/categorias/{id}
    // ─────────────────────────────────────────

    /// <summary>
    /// Retorna uma categoria ativa pelo ID.
    /// </summary>
    [HttpGet("{id:int}")]
    [EndpointName("ConsultarCategoriaPorId")]
    public async Task<ActionResult<CategoriaRespostaDTO>> GetCategoria(int id)
    {
        var categoria = await _bluxDbContext.Categorias
            .AsNoTracking() // Melhora performance — dados somente leitura, sem rastreamento do EF
            .Where(c => c.CategoriaId == id && c.CategoriaStatus == StatusGenerico.Ativo) // Garante que só retorna se estiver ativa
            .Select(c => new CategoriaRespostaDTO
            {
                CategoriaId = c.CategoriaId,
                CategoriaNome = c.CategoriaNome,
                // Converte o enum para string legível (ex: "Ativo", "Inativo")
                CategoriaStatus = c.CategoriaStatus.ToString(),
                // Conta apenas equipamentos não deletados (soft delete)
                TotalEquipamentos = c.Equipamentos!.Count(e => e.EquipamentoDataExclusao == null)
            })
            .FirstOrDefaultAsync();

        // 404 se não encontrar ou se estiver inativa
        if (categoria is null)
            return NotFound(new { mensagem = $"Categoria com id {id} não encontrada." });

        return Ok(categoria);
    }

    // ─────────────────────────────────────────
    // GET api/categorias/com-equipamentos
    // ─────────────────────────────────────────

    /// <summary>
    /// Retorna apenas as categorias ativas que possuem
    /// ao menos um equipamento não deletado vinculado.
    /// Útil para popular selects/dropdowns no frontend.
    /// </summary>
    [HttpGet("com-equipamentos")]
    [EndpointName("ConsultarCategoriasComEquipamentos")]
    public async Task<ActionResult<IEnumerable<CategoriaRespostaDTO>>> GetCategoriasComEquipamentos()
    {
        var categorias = await _bluxDbContext.Categorias
            .AsNoTracking() // Melhora performance — dados somente leitura, sem rastreamento do EF
            .Where(c => c.CategoriaStatus == StatusGenerico.Ativo             // Apenas categorias ativas
                     && c.Equipamentos!.Any(e => e.EquipamentoDataExclusao == null)) // Que tenham ao menos 1 equipamento ativo
            .Select(c => new CategoriaRespostaDTO
            {
                CategoriaId = c.CategoriaId,
                CategoriaNome = c.CategoriaNome,
                // Converte o enum para string legível (ex: "Ativo", "Inativo")
                CategoriaStatus = c.CategoriaStatus.ToString(),
                // Conta apenas equipamentos não deletados (soft delete)
                TotalEquipamentos = c.Equipamentos!.Count(e => e.EquipamentoDataExclusao == null)
            })
            .OrderBy(c => c.CategoriaNome) // Ordena alfabeticamente
            .ToListAsync();

        // 200 com lista vazia — lista vazia não é erro
        return Ok(categorias);
    }

    // ─────────────────────────────────────────
    // POST api/categorias (Admin)
    // ─────────────────────────────────────────

    /// <summary>
    /// Cria uma nova categoria.
    /// Restrito a usuários com papel Admin.
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin")] // Sobrescreve o [Authorize] da classe — exige papel Admin
    [EndpointName("CriarCategoria")]
    public async Task<ActionResult<CategoriaRespostaDTO>> PostCategoria(
        [FromBody] CategoriaSolicitarDTO categoriaSolicitaDTO)
    {
        // Verifica duplicidade de nome ignorando maiúsculas/minúsculas
        // Garante que "Impressora" e "impressora" sejam tratados como o mesmo nome
        var existe = await _bluxDbContext.Categorias
            .AnyAsync(c => c.CategoriaNome.ToLower() == categoriaSolicitaDTO.CategoriaNome.ToLower());

        // 409 Conflict — nome já cadastrado
        if (existe)
            return Conflict(new { mensagem = $"Já existe uma categoria com o nome '{categoriaSolicitaDTO.CategoriaNome}'." });

        // Cria a entidade com Trim() para remover espaços extras
        // Status sempre começa como Ativo — regra de negócio
        var categoria = new Categoria
        {
            CategoriaNome = categoriaSolicitaDTO.CategoriaNome.Trim(),
            CategoriaStatus = StatusGenerico.Ativo
        };

        // Persiste no banco e salva as alterações
        _bluxDbContext.Categorias.Add(categoria);
        await _bluxDbContext.SaveChangesAsync();

        // Monta o DTO de resposta com os dados da categoria recém-criada
        // TotalEquipamentos = 0 pois acabou de ser criada
        var resposta = new CategoriaRespostaDTO
        {
            CategoriaId = categoria.CategoriaId,
            CategoriaNome = categoria.CategoriaNome,
            CategoriaStatus = categoria.CategoriaStatus.ToString(),
            TotalEquipamentos = 0
        };

        // 201 Created — retorna o header Location apontando para GET api/categorias/{id}
        return CreatedAtAction(nameof(GetCategoria), new { id = categoria.CategoriaId }, resposta);
    }

    // ─────────────────────────────────────────
    // PUT api/categorias/{id} (Admin)
    // ─────────────────────────────────────────

    /// <summary>
    /// Atualiza o nome de uma categoria existente.
    /// Restrito a usuários com papel Admin.
    /// </summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")] // Sobrescreve o [Authorize] da classe — exige papel Admin
    [EndpointName("AlterarCategoria")]
    public async Task<ActionResult<CategoriaRespostaDTO>> PutCategoria(
        int id, [FromBody] CategoriaSolicitarDTO categoriaSolicitaDTO)
    {
        // Busca a categoria pelo ID sem filtro de status
        // Admin pode editar mesmo que esteja inativa
        var categoria = await _bluxDbContext.Categorias
            .FirstOrDefaultAsync(c => c.CategoriaId == id);

        // 404 se não encontrar
        if (categoria is null)
            return NotFound(new { mensagem = $"Categoria com id {id} não encontrada." });

        // Verifica duplicidade ignorando a própria categoria
        // O && c.CategoriaId != id garante que não compara com ela mesma
        var nomeEmUso = await _bluxDbContext.Categorias
            .AnyAsync(c => c.CategoriaNome.ToLower() == categoriaSolicitaDTO.CategoriaNome.ToLower()
                        && c.CategoriaId != id);

        // 409 Conflict — nome já pertence a outra categoria
        if (nomeEmUso)
            return Conflict(new { mensagem = $"Já existe uma categoria com o nome '{categoriaSolicitaDTO.CategoriaNome}'." });

        // Atualiza o nome com Trim() para remover espaços extras
        categoria.CategoriaNome = categoriaSolicitaDTO.CategoriaNome.Trim();
        await _bluxDbContext.SaveChangesAsync();

        // Monta o DTO de resposta com os dados atualizados
        var resposta = new CategoriaRespostaDTO
        {
            CategoriaId = categoria.CategoriaId,
            CategoriaNome = categoria.CategoriaNome,
            CategoriaStatus = categoria.CategoriaStatus.ToString(),
            // Recalcula o total de equipamentos ativos vinculados à categoria
            TotalEquipamentos = await _bluxDbContext.Equipamentos
                .CountAsync(e => e.CategoriaId == id && e.EquipamentoDataExclusao == null)
        };

        // 200 com os dados atualizados
        return Ok(resposta);
    }

    // ─────────────────────────────────────────
    // DELETE api/categorias/{id} (Admin) — soft delete
    // ─────────────────────────────────────────

    /// <summary>
    /// Desativa uma categoria (soft delete).
    /// O registro não é removido do banco — apenas marcado como Inativo.
    /// Restrito a usuários com papel Admin.
    /// </summary>
    [HttpPatch("{id:int}/desativar")]
    [Authorize(Roles = "Admin")] // Sobrescreve o [Authorize] da classe — exige papel Admin
    [EndpointName("DesativarCategoria")]
    public async Task<ActionResult> DeleteCategoria(int id)
    {
        // Busca a categoria pelo ID sem filtro de status
        // É necessário buscar mesmo inativas para retornar o erro correto
        var categoria = await _bluxDbContext.Categorias
            .FirstOrDefaultAsync(c => c.CategoriaId == id);

        // 404 se não encontrar
        if (categoria is null)
            return NotFound(new { mensagem = $"Categoria com id {id} não encontrada." });

        // 400 se já estiver inativa — evita operação desnecessária no banco
        if (categoria.CategoriaStatus == StatusGenerico.Inativo)
            return BadRequest(new { mensagem = "Categoria já está inativa." });

        // Soft delete — apenas muda o status para Inativo, não remove o registro
        // Preserva o histórico e os equipamentos vinculados
        categoria.CategoriaStatus = StatusGenerico.Inativo;
        await _bluxDbContext.SaveChangesAsync();

        // 200 com mensagem de confirmação
        return Ok(new { mensagem = $"Categoria '{categoria.CategoriaNome}' desativada com sucesso." });
    }

    /// <summary>
    /// Ativa uma categoria.
    /// Restrito a usuários com papel Admin.
    /// </summary>
    [HttpPatch("{id:int}/ativar")]
    [Authorize(Roles = "Admin")] // Sobrescreve o [Authorize] da classe — exige papel Admin
    [EndpointName("AtivarCategoria")]
    public async Task<ActionResult> AtivaCategoria(int id)
    {
        // Busca a categoria pelo ID sem filtro de status
        // É necessário buscar mesmo inativas para retornar o erro correto
        var categoria = await _bluxDbContext.Categorias
            .FirstOrDefaultAsync(c => c.CategoriaId == id);

        // 404 se não encontrar
        if (categoria is null)
            return NotFound(new { mensagem = $"Categoria com id {id} não encontrada." });

        // 400 se já estiver inativa — evita operação desnecessária no banco
        if (categoria.CategoriaStatus == StatusGenerico.Ativo)
            return BadRequest(new { mensagem = "Categoria já está ativa." });

        // Apenas muda o status para ativo, não remove o registro
        // Preserva o histórico e os equipamentos vinculados
        categoria.CategoriaStatus = StatusGenerico.Ativo;
        await _bluxDbContext.SaveChangesAsync();

        // 200 com mensagem de confirmação
        return Ok(new { mensagem = $"Categoria '{categoria.CategoriaNome}' ativada com sucesso." });
    }
}
