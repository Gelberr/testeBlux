using BluxApi.Models_Domain.Entities;

namespace BluxApi.Interface
{
    // Interfaces/IEquipamentoRepository.cs
    public interface IEquipamentoRepository
    {
        Task<(IEnumerable<Equipamento> Items, int Total)> ListarAsync(
            int pagina,
            int tamanhoPagina,
            string? filtroNome,
            string? filtroTipo,
            string? filtroStatus);

        Task<Equipamento?> ObterPorIdAsync(int id);
        Task<bool> NumeroSerieExisteAsync(string numeroSerie, int? ignorarId = null);
        Task<IEnumerable<Equipamento>> ObterTodosAsync(); // para o relatório
        Task AdicionarAsync(Equipamento equipamento);
        Task AtualizarAsync(Equipamento equipamento);
        Task RemoverAsync(Equipamento equipamento);
        Task SalvarAsync();
    }

}
