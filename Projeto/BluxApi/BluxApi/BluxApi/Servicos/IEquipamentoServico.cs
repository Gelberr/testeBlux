using BluxApi.DTOs;
using BluxApi.Models_Domain.Enums;

namespace BluxApi.Servicos
{
    public interface IEquipamentoServico
    {
        Task<ResultadoServico<EquipamentoRespostaDTO>> CriarAsync(EquipamentoSolicitarDTO dto);
        Task<ResultadoServico<List<EquipamentoRespostaDTO>>> ListarAsync(
            int? categoriaId, EquipamentoStatus? status,
            string? busca, int pagina, int tamanhoPagina);
        Task<ResultadoServico<EquipamentoRespostaDTO>> BuscarPorIdAsync(int id);
        Task<ResultadoServico<EquipamentoRespostaDTO>> AtualizarAsync(int id, EquipamentoSolicitarDTO dto);
        Task<ResultadoServico<string>> DeletarAsync(int id);
    }

}
