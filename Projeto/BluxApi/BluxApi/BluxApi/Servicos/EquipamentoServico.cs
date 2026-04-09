using BluxApi.DTOs;
using BluxApi.Infraestrutura.Data_Context;
using BluxApi.Models_Domain.Entities;
using BluxApi.Models_Domain.Enums;
using Microsoft.EntityFrameworkCore;
using System;

namespace BluxApi.Servicos;

public class EquipamentoServico: IEquipamentoServico
{
    private readonly BluxDbContext _context;

    public EquipamentoServico(BluxDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Cria um novo equipamento no sistema.
    /// </summary>
    public async Task<ResultadoServico<EquipamentoRespostaDTO>> CriarAsync(EquipamentoSolicitarDTO dto)
    {
        // Verifica se a categoria informada existe no banco
        var categoria = await _context.Categorias
            .FirstOrDefaultAsync(c => c.CategoriaId == dto.CategoriaId);

        // Retorna erro se a categoria não existir
        if (categoria is null)
            return ResultadoServico<EquipamentoRespostaDTO>.Erro("Categoria não encontrada.");

        // Regra de negócio: não permite vincular equipamento a categoria inativa
        if (categoria.CategoriaStatus != StatusGenerico.Ativo)
            return ResultadoServico<EquipamentoRespostaDTO>.Erro("Não é possível adicionar equipamentos a uma categoria inativa.");

        // Verifica se já existe um equipamento com o mesmo número de série
        // Número de série é único por equipamento — regra de negócio
        var serieJaExiste = await _context.Equipamentos
            .AnyAsync(e => e.EquipamentoNumeroSerie == dto.EquipamentoNumeroSerie);

        if (serieJaExiste)
            return ResultadoServico<EquipamentoRespostaDTO>.Erro("Já existe um equipamento com esse número de série.");

        // Cria a entidade Equipamento com os dados do DTO
        // DataCadastro é sempre definida pelo servidor — nunca pelo cliente
        var equipamento = new Equipamento
        {
            EquipamentoNome = dto.EquipamentoNome,
            EquipamentoTipo = dto.EquipamentoTipo,
            EquipamentoNumeroSerie = dto.EquipamentoNumeroSerie,
            EquipamentoDataAquisicao = dto.EquipamentoDataAquisicao,
            EquipamentoStatus = dto.EquipamentoStatus,
            EquipamentoImagemUrl = dto.EquipamentoImagemUrl,
            EquipamentoDataCadastro = DateTime.UtcNow, // Definido pelo servidor
            CategoriaId = dto.CategoriaId
        };

        // Persiste no banco e salva as alterações
        _context.Equipamentos.Add(equipamento);
        await _context.SaveChangesAsync();

        // Retorna o equipamento criado mapeado para o DTO de resposta
        return ResultadoServico<EquipamentoRespostaDTO>.Ok(MapearResposta(equipamento, categoria));
    }

    /// <summary>
    /// Lista equipamentos com suporte a filtros por categoria, status e busca textual.
    /// Suporta paginação para evitar sobrecarga de dados.
    /// </summary>
    public async Task<ResultadoServico<List<EquipamentoRespostaDTO>>> ListarAsync(
        int? categoriaId,
        EquipamentoStatus? status,
        string? busca,
        int pagina,
        int tamanhoPagina)
    {
        // Monta a query base incluindo a Categoria
        // AsQueryable() permite adicionar filtros dinamicamente antes de ir ao banco
        var query = _context.Equipamentos
            .Include(e => e.Categoria)
            .AsQueryable();

        // Filtro por categoria — aplicado apenas se informado
        if (categoriaId.HasValue)
            query = query.Where(e => e.CategoriaId == categoriaId.Value);

        // Filtro por status — aplicado apenas se informado
        if (status.HasValue)
            query = query.Where(e => e.EquipamentoStatus == status.Value);

        // Filtro de busca textual — pesquisa em Nome, Tipo e Número de Série
        if (!string.IsNullOrWhiteSpace(busca))
            query = query.Where(e =>
                e.EquipamentoNome.Contains(busca) ||
                e.EquipamentoTipo.Contains(busca) ||
                e.EquipamentoNumeroSerie.Contains(busca));

        var total = await query.CountAsync(); // ← adiciona antes do Skip/Take

        // Aplica paginação:
        // Skip pula os registros das páginas anteriores
        // Take limita a quantidade de registros retornados
        var equipamentos = await query
            .Skip((pagina - 1) * tamanhoPagina)
            .Take(tamanhoPagina)
            .ToListAsync();

        // Mapeia cada equipamento para o DTO de resposta
        var resposta = equipamentos
            .Select(e => MapearResposta(e, e.Categoria))
            .ToList();

        return ResultadoServico<List<EquipamentoRespostaDTO>>.Ok(resposta, total); // ← passa o total
    }

    /// <summary>
    /// Busca um equipamento pelo ID.
    /// </summary>
    public async Task<ResultadoServico<EquipamentoRespostaDTO>> BuscarPorIdAsync(int id)
    {
        // Busca o equipamento pelo ID incluindo a Categoria
        // O Include é necessário para retornar o CategoriaNome no DTO
        var equipamento = await _context.Equipamentos
            .Include(e => e.Categoria)
            .FirstOrDefaultAsync(e => e.EquipamentoId == id);

        // Retorna erro se o equipamento não existir
        if (equipamento is null)
            return ResultadoServico<EquipamentoRespostaDTO>.Erro("Equipamento não encontrado.");

        return ResultadoServico<EquipamentoRespostaDTO>.Ok(
            MapearResposta(equipamento, equipamento.Categoria));
    }

    /// <summary>
    /// Atualiza os dados de um equipamento existente.
    /// </summary>
    public async Task<ResultadoServico<EquipamentoRespostaDTO>> AtualizarAsync(int id, EquipamentoSolicitarDTO dto)
    {
        // Busca o equipamento pelo ID incluindo a Categoria atual
        var equipamento = await _context.Equipamentos
            .Include(e => e.Categoria)
            .FirstOrDefaultAsync(e => e.EquipamentoId == id);

        // Retorna erro se o equipamento não existir
        if (equipamento is null)
            return ResultadoServico<EquipamentoRespostaDTO>.Erro("Equipamento não encontrado.");

        // Verifica se a nova categoria informada existe no banco
        var categoria = await _context.Categorias
            .FirstOrDefaultAsync(c => c.CategoriaId == dto.CategoriaId);

        if (categoria is null)
            return ResultadoServico<EquipamentoRespostaDTO>.Erro("Categoria não encontrada.");

        if (categoria.CategoriaStatus != StatusGenerico.Ativo)
            return ResultadoServico<EquipamentoRespostaDTO>.Erro("Não é possível mover equipamento para uma categoria inativa.");

        // Verifica se o número de série já pertence a outro equipamento
        // O && e.EquipamentoId != id garante que não compara com ele mesmo
        var serieJaExiste = await _context.Equipamentos
            .AnyAsync(e => e.EquipamentoNumeroSerie == dto.EquipamentoNumeroSerie
                        && e.EquipamentoId != id);

        if (serieJaExiste)
            return ResultadoServico<EquipamentoRespostaDTO>.Erro("Já existe um equipamento com esse número de série.");

        // Atualiza os campos com os novos dados do DTO
        equipamento.EquipamentoNome = dto.EquipamentoNome;
        equipamento.EquipamentoTipo = dto.EquipamentoTipo;
        equipamento.EquipamentoNumeroSerie = dto.EquipamentoNumeroSerie;
        equipamento.EquipamentoDataAquisicao = dto.EquipamentoDataAquisicao;
        equipamento.EquipamentoStatus = dto.EquipamentoStatus;
        equipamento.EquipamentoImagemUrl = dto.EquipamentoImagemUrl;
        equipamento.CategoriaId = dto.CategoriaId;
        // DataAlteracao sempre definida pelo servidor no momento da atualização
        equipamento.EquipamentoDataAlteracao = DateTime.UtcNow;

        // Salva as alterações no banco
        await _context.SaveChangesAsync();

        return ResultadoServico<EquipamentoRespostaDTO>.Ok(MapearResposta(equipamento, categoria));
    }

    /// <summary>
    /// Remove um equipamento do sistema.
    /// Não é permitido remover equipamentos que estejam em uso.
    /// </summary>
    public async Task<ResultadoServico<string>> DeletarAsync(int id)
    {
        // Busca o equipamento pelo ID
        var equipamento = await _context.Equipamentos
            .FirstOrDefaultAsync(e => e.EquipamentoId == id);

        // Retorna erro se o equipamento não existir
        if (equipamento is null)
            return ResultadoServico<string>.Erro("Equipamento não encontrado.");

        // Regra de negócio: não permite deletar equipamento em uso
        // EmManutencao e Emprestado indicam que o equipamento está sendo utilizado
        if (equipamento.EquipamentoStatus == EquipamentoStatus.Manutencao) // || equipamento.EquipamentoStatus == EquipamentoStatus.Emprestado)
            return ResultadoServico<string>.Erro(
                $"Não é possível excluir. O equipamento está com status '{equipamento.EquipamentoStatus}'.");

        // Remove o equipamento e salva as alterações
        _context.Equipamentos.Remove(equipamento);
        await _context.SaveChangesAsync();

        return ResultadoServico<string>.Ok("Equipamento removido com sucesso.");
    }

    /// <summary>
    /// Mapeia a entidade Equipamento para o DTO de resposta.
    /// Centraliza o mapeamento para evitar repetição de código.
    /// </summary>
    private static EquipamentoRespostaDTO MapearResposta(Equipamento equipamento, Categoria categoria)
    {
        return new EquipamentoRespostaDTO
        {
            EquipamentoId = equipamento.EquipamentoId,
            EquipamentoNome = equipamento.EquipamentoNome,
            EquipamentoTipo = equipamento.EquipamentoTipo,
            EquipamentoNumeroSerie = equipamento.EquipamentoNumeroSerie,
            EquipamentoDataAquisicao = equipamento.EquipamentoDataAquisicao,
            // Converte o enum para string legível (ex: "Disponivel", "EmManutencao")
            EquipamentoStatus = equipamento.EquipamentoStatus.ToString(),
            EquipamentoImagemUrl = equipamento.EquipamentoImagemUrl,
            EquipamentoDataCadastro = equipamento.EquipamentoDataCadastro,
            EquipamentoDataAlteracao = equipamento.EquipamentoDataAlteracao,
            CategoriaId = categoria.CategoriaId,
            CategoriaNome = categoria.CategoriaNome
        };
    }

    /// <summary>
    /// Retorna todos os equipamentos sem paginação para geração de relatórios.
    /// </summary>
    public async Task<ResultadoServico<List<EquipamentoRespostaDTO>>> ObterTodosAsync()
    {
        var equipamentos = await _context.Equipamentos
            .Include(e => e.Categoria)
            .ToListAsync();

        var resposta = equipamentos
            .Select(e => MapearResposta(e, e.Categoria))
            .ToList();

        return ResultadoServico<List<EquipamentoRespostaDTO>>.Ok(resposta);
    }


}

