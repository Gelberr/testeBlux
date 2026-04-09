using BluxApi.DTOs;

namespace BluxApi.Servicos
{
    // ✅ Crie a interface
    public interface ICategoriaServico
    {
        Task<ResultadoServico<CategoriaRespostaDTO>> CriarAsync(CategoriaSolicitarDTO dto);
        Task<ResultadoServico<List<CategoriaRespostaDTO>>> ListarAsync();
        Task<ResultadoServico<CategoriaRespostaDTO>> BuscarPorIdAsync(int id);
        Task<ResultadoServico<CategoriaRespostaDTO>> AtualizarAsync(int id, CategoriaSolicitarDTO dto);
        Task<ResultadoServico<string>> DeletarAsync(int id);
    }

}
