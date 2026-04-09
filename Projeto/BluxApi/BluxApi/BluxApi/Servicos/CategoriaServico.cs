using BluxApi.DTOs;
using BluxApi.Infraestrutura.Data_Context;
using BluxApi.Models_Domain.Entities;
using BluxApi.Models_Domain.Enums;
using Microsoft.EntityFrameworkCore;
using System;

namespace BluxApi.Servicos;

public class CategoriaServico: ICategoriaServico
{
    private readonly BluxDbContext _context;

    public CategoriaServico(BluxDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Cria uma nova categoria no sistema.
    /// </summary>
    public async Task<ResultadoServico<CategoriaRespostaDTO>> CriarAsync(CategoriaSolicitarDTO dto)
    {
        // Verifica se já existe uma categoria com o mesmo nome
        // Evita duplicidade no banco de dados
        var nomeJaExiste = await _context.Categorias
            .AnyAsync(c => c.CategoriaNome == dto.CategoriaNome);

        if (nomeJaExiste)
            return ResultadoServico<CategoriaRespostaDTO>.Erro("Já existe uma categoria com esse nome.");

        // Cria a entidade Categoria
        // Status sempre começa como Ativa — regra de negócio
        var categoria = new Categoria
        {
            CategoriaNome = dto.CategoriaNome,
            CategoriaStatus = StatusGenerico.Ativo
        };

        // Persiste no banco e salva as alterações
        _context.Categorias.Add(categoria);
        await _context.SaveChangesAsync();

        // Retorna a categoria criada mapeada para o DTO de resposta
        // TotalEquipamentos = 0 pois acabou de ser criada
        return ResultadoServico<CategoriaRespostaDTO>.Ok(MapearResposta(categoria, 0));
    }

    /// <summary>
    /// Retorna todas as categorias cadastradas com o total de equipamentos vinculados.
    /// </summary>
    public async Task<ResultadoServico<List<CategoriaRespostaDTO>>> ListarAsync()
    {
        // Busca todas as categorias incluindo os equipamentos vinculados
        // O Include é necessário para calcular o TotalEquipamentos
        var categorias = await _context.Categorias
            .Include(c => c.Equipamentos)
            .ToListAsync();

        // Mapeia cada categoria para o DTO de resposta
        // passando a contagem de equipamentos vinculados
        var resposta = categorias
            .Select(c => MapearResposta(c, c.Equipamentos.Count))
            .ToList();

        return ResultadoServico<List<CategoriaRespostaDTO>>.Ok(resposta);
    }

    /// <summary>
    /// Busca uma categoria pelo ID.
    /// </summary>
    public async Task<ResultadoServico<CategoriaRespostaDTO>> BuscarPorIdAsync(int id)
    {
        // Busca a categoria pelo ID incluindo os equipamentos vinculados
        // O Include é necessário para calcular o TotalEquipamentos
        var categoria = await _context.Categorias
            .Include(c => c.Equipamentos)
            .FirstOrDefaultAsync(c => c.CategoriaId == id);

        // Retorna erro se a categoria não existir
        if (categoria is null)
            return ResultadoServico<CategoriaRespostaDTO>.Erro("Categoria não encontrada.");

        return ResultadoServico<CategoriaRespostaDTO>.Ok(
            MapearResposta(categoria, categoria.Equipamentos.Count));
    }

    /// <summary>
    /// Atualiza o nome de uma categoria existente.
    /// </summary>
    public async Task<ResultadoServico<CategoriaRespostaDTO>> AtualizarAsync(int id, CategoriaSolicitarDTO dto)
    {
        // Busca a categoria pelo ID incluindo os equipamentos vinculados
        // O Include é necessário para retornar o TotalEquipamentos atualizado
        var categoria = await _context.Categorias
            .Include(c => c.Equipamentos)
            .FirstOrDefaultAsync(c => c.CategoriaId == id);

        // Retorna erro se a categoria não existir
        if (categoria is null)
            return ResultadoServico<CategoriaRespostaDTO>.Erro("Categoria não encontrada.");

        // Verifica se outro registro já usa o mesmo nome
        // O && c.CategoriaId != id garante que não compara com ela mesma
        var nomeJaExiste = await _context.Categorias
            .AnyAsync(c => c.CategoriaNome == dto.CategoriaNome && c.CategoriaId != id);

        if (nomeJaExiste)
            return ResultadoServico<CategoriaRespostaDTO>.Erro("Já existe uma categoria com esse nome.");

        // Atualiza o nome e salva as alterações
        categoria.CategoriaNome = dto.CategoriaNome;
        await _context.SaveChangesAsync();

        return ResultadoServico<CategoriaRespostaDTO>.Ok(
            MapearResposta(categoria, categoria.Equipamentos.Count));
    }

    /// <summary>
    /// Remove uma categoria do sistema.
    /// Não é permitido remover categorias que possuem equipamentos vinculados.
    /// </summary>
    public async Task<ResultadoServico<string>> DeletarAsync(int id)
    {
        // Busca a categoria pelo ID incluindo os equipamentos vinculados
        // O Include é necessário para verificar se há equipamentos antes de deletar
        var categoria = await _context.Categorias
            .Include(c => c.Equipamentos)
            .FirstOrDefaultAsync(c => c.CategoriaId == id);

        // Retorna erro se a categoria não existir
        if (categoria is null)
            return ResultadoServico<string>.Erro("Categoria não encontrada.");

        // Regra de negócio: não permite deletar se houver equipamentos vinculados
        // Evita inconsistência de dados (equipamento sem categoria)
        if (categoria.Equipamentos.Any())
            return ResultadoServico<string>.Erro(
                $"Não é possível excluir. Existem {categoria.Equipamentos.Count} equipamento(s) vinculado(s).");

        // Remove a categoria e salva as alterações
        _context.Categorias.Remove(categoria);
        await _context.SaveChangesAsync();

        return ResultadoServico<string>.Ok("Categoria removida com sucesso.");
    }

    /// <summary>
    /// Mapeia a entidade Categoria para o DTO de resposta.
    /// Centraliza o mapeamento para evitar repetição de código.
    /// </summary>
    private static CategoriaRespostaDTO MapearResposta(Categoria categoria, int totalEquipamentos)
    {
        return new CategoriaRespostaDTO
        {
            CategoriaId = categoria.CategoriaId,
            CategoriaNome = categoria.CategoriaNome,
            // Converte o enum para string legível (ex: "Ativa", "Inativa")
            CategoriaStatus = categoria.CategoriaStatus.ToString(),
            TotalEquipamentos = totalEquipamentos
        };
    }
}

