using BluxApi.Infraestrutura.Data_Context;
using BluxApi.Interface;
using BluxApi.Models_Domain.Entities;
using BluxApi.Models_Domain.Enums;
using Microsoft.EntityFrameworkCore;
using System;

namespace BluxApi.Repositorio
{
    // Repositories/EquipamentoRepository.cs
    public class EquipamentoRepository : IEquipamentoRepository
    {
        private readonly BluxDbContext _context;

        public EquipamentoRepository(BluxDbContext context)
        {
            _context = context;
        }

        public async Task<(IEnumerable<Equipamento> Items, int Total)> ListarAsync(
            int pagina,
            int tamanhoPagina,
            string? filtroNome,
            string? filtroTipo,
            string? filtroStatus)
        {
            var query = _context.Equipamentos.AsQueryable();

            if (!string.IsNullOrWhiteSpace(filtroNome))
                query = query.Where(e => e.EquipamentoNome.Contains(filtroNome));

            if (!string.IsNullOrWhiteSpace(filtroTipo))
                query = query.Where(e => e.EquipamentoTipo.Contains(filtroTipo));

            if (!string.IsNullOrWhiteSpace(filtroStatus))
            {
                if (Enum.TryParse<EquipamentoStatus>(filtroStatus, ignoreCase: true, out var statusEnum))
                    query = query.Where(e => e.EquipamentoStatus == statusEnum);
            }
                

            var total = await query.CountAsync();

            var items = await query
                .Skip((pagina - 1) * tamanhoPagina)
                .Take(tamanhoPagina)
                .ToListAsync();

            return (items, total);
        }

        public async Task<Equipamento?> ObterPorIdAsync(int id)
            => await _context.Equipamentos.FindAsync(id);

        public async Task<bool> NumeroSerieExisteAsync(string numeroSerie, int? ignorarId = null)
            => await _context.Equipamentos.AnyAsync(e =>
                e.EquipamentoNumeroSerie == numeroSerie && e.EquipamentoId != ignorarId);

        public async Task<IEnumerable<Equipamento>> ObterTodosAsync()
            => await _context.Equipamentos.ToListAsync();

        public async Task AdicionarAsync(Equipamento equipamento)
            => await _context.Equipamentos.AddAsync(equipamento);

        public async Task AtualizarAsync(Equipamento equipamento)
            => _context.Equipamentos.Update(equipamento);

        public async Task RemoverAsync(Equipamento equipamento)
            => _context.Equipamentos.Remove(equipamento);

        public async Task SalvarAsync()
            => await _context.SaveChangesAsync();
    }

}
