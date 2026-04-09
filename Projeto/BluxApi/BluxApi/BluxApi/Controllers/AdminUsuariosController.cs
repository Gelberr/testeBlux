using BluxApi.DTOs;
using BluxApi.Infraestrutura.Data_Context;
using BluxApi.Models_Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BluxApi.Controllers;

/// <summary>
/// Controller responsável pela administração de usuários do sistema.
/// Todos os endpoints são restritos a usuários com perfil Admin.
/// Permite listar, buscar, alterar role/status e remover usuários.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")] // Todos os endpoints exigem perfil Admin
public class AdminUsuariosController : ControllerBase
{
    // Instância do contexto do banco de dados injetada via construtor (Injeção de Dependência)
    private readonly BluxDbContext _bluxDbContext;

    /// <summary>
    /// Construtor — o ASP.NET injeta automaticamente o BluxDbContext
    /// registrado no Program.cs via AddDbContext.
    /// </summary>
    public AdminUsuariosController(BluxDbContext context)
    {
        _bluxDbContext = context;
    }

    // ══════════════════════════════════════════════════════════════
    // GET api/admin/usuarios?pagina=1&tamanhoPagina=10
    // Lista todos os usuários cadastrados com paginação.
    // Inclui usuários ativos e inativos — sem filtro de status.
    //
    // Parâmetros de query (opcionais):
    //   - pagina        : número da página (padrão: 1)
    //   - tamanhoPagina : registros por página (padrão: 10, máximo: 50)
    // ══════════════════════════════════════════════════════════════

    /// <summary>
    /// Lista todos os usuários do sistema com paginação.
    /// Retorna ativos e inativos — visão completa para o Admin.
    /// </summary>
    [HttpGet("usuarios")]
    public async Task<IActionResult> ListarUsuarios(
        [FromQuery] int pagina = 1,
        [FromQuery] int tamanhoPagina = 10)
    {
        // Garante que o tamanho da página fique entre 1 e 50
        // Math.Clamp impede valores absurdos como tamanhoPagina=99999
        tamanhoPagina = Math.Clamp(tamanhoPagina, 1, 50);

        // AsNoTracking() melhora a performance em consultas somente leitura —
        // o EF Core não rastreia as entidades retornadas na memória
        var query = _bluxDbContext.Usuarios.AsNoTracking();

        // Conta o total de registros ANTES de paginar
        // Necessário para o front-end calcular o total de páginas
        var total = await query.CountAsync();

        // Aplica ordenação e paginação, depois projeta para o DTO de resposta
        // Select() projeta para DTO — evita expor campos sensíveis como UsuarioSenha
        var usuarios = await query
            .OrderBy(u => u.UsuarioNome) // ordena alfabeticamente por nome
            .Skip((pagina - 1) * tamanhoPagina) // ex: página 3, tamanho 10 → pula 20 registros
            .Take(tamanhoPagina)                // pega apenas os próximos N registros
            .Select(u => new UsuarioRespostaDTO
            {
                UsuarioId = u.UsuarioId,
                UsuarioNome = u.UsuarioNome,
                UsuarioEmail = u.UsuarioEmail,
                UsuarioRole = u.UsuarioRole,
                UsuarioStatus = u.UsuarioStatus.ToString(), // converte enum para string legível
                UsuarioDataCadastro = u.DataCadastro
            })
            .ToListAsync();

        // 200 OK com dados paginados e metadados de navegação
        return Ok(new
        {
            total,                                                              // total de registros encontrados
            pagina,                                                             // página atual
            tamanhoPagina,                                                      // registros por página
            totalPaginas = (int)Math.Ceiling((double)total / tamanhoPagina),   // total de páginas calculado
            dados = usuarios                                             // lista de usuários da página
        });
    }

    // ══════════════════════════════════════════════════════════════
    // GET api/admin/usuarios/{id}
    // Busca um usuário específico pelo ID.
    // Retorna 404 se o usuário não existir.
    // ══════════════════════════════════════════════════════════════

    /// <summary>
    /// Retorna os dados de um usuário específico pelo ID.
    /// </summary>
    [HttpGet("usuarios/{id:int}")] // {id:int} garante que só aceita inteiros na rota
    public async Task<IActionResult> BuscarUsuario(int id)
    {
        // Busca pelo ID e projeta direto para o DTO
        // Select() evita carregar UsuarioSenha e outros dados sensíveis
        var usuario = await _bluxDbContext.Usuarios
            .AsNoTracking()
            .Where(u => u.UsuarioId == id)
            .Select(u => new UsuarioRespostaDTO
            {
                UsuarioId = u.UsuarioId,
                UsuarioNome = u.UsuarioNome,
                UsuarioEmail = u.UsuarioEmail,
                UsuarioRole = u.UsuarioRole,
                UsuarioStatus = u.UsuarioStatus.ToString(), // converte enum para string legível
                UsuarioDataCadastro = u.DataCadastro
            })
            .FirstOrDefaultAsync(); // retorna null se não encontrar

        // 404 — usuário não existe no banco
        if (usuario is null)
            return NotFound(new { mensagem = "Usuário não encontrado." });

        // 200 OK com os dados do usuário
        return Ok(usuario);
    }

    // ══════════════════════════════════════════════════════════════
    // PATCH api/admin/usuarios/{id}/role
    // Altera a role de um usuário (User ↔ Admin).
    // Usa PATCH pois é uma atualização parcial — apenas o campo Role.
    //
    // Roles válidas: "User" | "Admin"
    // ══════════════════════════════════════════════════════════════

    /// <summary>
    /// Altera a role de um usuário (User ↔ Admin).
    /// Valida se a role informada é permitida antes de aplicar.
    /// </summary>
    [HttpPatch("usuarios/{id:int}/role")]
    public async Task<IActionResult> AlterarRole(int id, [FromBody] string novaRole)
    {
        // ── Validação: Role permitida ─────────────────────────────
        // Define as roles aceitas pelo sistema
        // Contains verifica se a novaRole está dentro das opções válidas
        var rolesValidas = new[] { "User", "Admin" };

        // 400 Bad Request — role informada não existe no sistema
        if (!rolesValidas.Contains(novaRole))
            return BadRequest(new { mensagem = $"Role inválida. Use: {string.Join(", ", rolesValidas)}" });

        // FindAsync busca pela chave primária com rastreamento para permitir update
        var usuario = await _bluxDbContext.Usuarios.FindAsync(id);

        // 404 — usuário não existe no banco
        if (usuario is null)
            return NotFound(new { mensagem = "Usuário não encontrado." });

        // Atualiza apenas o campo Role — o EF Core detecta a mudança via change tracking
        usuario.UsuarioRole = novaRole;

        // Persiste as alterações no banco
        await _bluxDbContext.SaveChangesAsync();

        // 200 OK com mensagem descritiva confirmando a alteração
        return Ok(new { mensagem = $"Role do usuário '{usuario.UsuarioNome}' alterada para '{novaRole}'." });
    }

    // ══════════════════════════════════════════════════════════════
    // PATCH api/admin/usuarios/{id}/nome
    // Altera o nome de um usuário específico.
    // Usa PATCH pois é uma atualização parcial — apenas o campo Nome.
    // ══════════════════════════════════════════════════════════════

    /// <summary>
    /// Altera o nome de um usuário.
    /// Valida tamanho mínimo e máximo antes de aplicar.
    /// Atualiza DataAlteracao automaticamente.
    /// </summary>
    [HttpPatch("usuarios/{id:int}/nome")]
    public async Task<IActionResult> AlterarNome(int id, [FromBody] AlterarNomeDTO dto)
    {
        // FindAsync busca pela chave primária com rastreamento para permitir update
        var usuario = await _bluxDbContext.Usuarios.FindAsync(id);

        // 404 — usuário não existe no banco
        if (usuario is null)
            return NotFound(new { mensagem = "Usuário não encontrado." });

        // Normaliza o nome: remove espaços extras nas bordas
        var novoNome = dto.NovoNome.Trim();

        // 400 — evita operação desnecessária se o nome já é o mesmo
        if (usuario.UsuarioNome == novoNome)
            return BadRequest(new { mensagem = "O nome informado é igual ao nome atual." });

        // Atualiza o campo Nome e registra a data de alteração
        usuario.UsuarioNome = novoNome;
        usuario.DataAlteracao = DateTime.UtcNow;

        // Persiste as alterações no banco
        await _bluxDbContext.SaveChangesAsync();

        // 200 OK com mensagem descritiva confirmando a alteração
        return Ok(new { mensagem = $"Nome do usuário alterado para '{novoNome}'." });
    }

    // ══════════════════════════════════════════════════════════════
    // PATCH api/admin/usuarios/{id}/status
    // Ativa ou desativa um usuário (soft delete/reativação).
    // Usa PATCH pois é uma atualização parcial — apenas o campo Status.
    //
    // Status válidos: Ativo | Inativo (enum StatusGenerico)
    // ══════════════════════════════════════════════════════════════

    /// <summary>
    /// Ativa ou desativa a conta de um usuário.
    /// Evita operação desnecessária se o status já for o mesmo.
    /// </summary>
    [HttpPatch("usuarios/{id:int}/status")]
    public async Task<IActionResult> AlterarStatus(int id, [FromBody] StatusGenerico novoStatus)
    {
        // FindAsync busca pela chave primária com rastreamento para permitir update
        var usuario = await _bluxDbContext.Usuarios.FindAsync(id);

        // 404 — usuário não existe no banco
        if (usuario is null)
            return NotFound(new { mensagem = "Usuário não encontrado." });

        // 400 — evita operação desnecessária se o status já é o mesmo
        if (usuario.UsuarioStatus == novoStatus)
            return BadRequest(new { mensagem = $"O usuário já está com status '{novoStatus}'." });

        // Atualiza apenas o campo Status — o EF Core detecta a mudança via change tracking
        usuario.UsuarioStatus = novoStatus;

        // Persiste as alterações no banco
        await _bluxDbContext.SaveChangesAsync();

        // 200 OK com mensagem descritiva confirmando a alteração
        return Ok(new { mensagem = $"Status do usuário '{usuario.UsuarioNome}' alterado para '{novoStatus}'." });
    }

    // ══════════════════════════════════════════════════════════════
    // DELETE api/admin/usuarios/{id}
    // Hard delete — remove permanentemente o usuário do banco.
    // ⚠️ Operação irreversível — use com cautela.
    //
    // Proteção especial: impede que o Admin delete a si mesmo.
    // ══════════════════════════════════════════════════════════════

    /// <summary>
    /// Remove permanentemente um usuário do banco (hard delete).
    /// ⚠️ Irreversível — diferente do soft delete do UsuariosController.
    /// O Admin não pode deletar a si mesmo por este endpoint.
    /// </summary>
    [HttpDelete("usuarios/{id:int}")]
    public async Task<IActionResult> DeletarUsuario(int id)
    {
        // FindAsync busca pela chave primária com rastreamento
        // Necessário manter rastreamento para o Remove() funcionar corretamente
        var usuario = await _bluxDbContext.Usuarios.FindAsync(id);

        // 404 — usuário não existe no banco
        if (usuario is null)
            return NotFound(new { mensagem = "Usuário não encontrado." });

        // ── Proteção: Auto-exclusão ───────────────────────────────
        // Extrai o ID do Admin logado a partir das claims do token JWT
        // ClaimTypes.NameIdentifier é a claim padrão que armazena o ID no token
        // O ! suprime o aviso de null — a claim sempre existe se o usuário está autenticado
        var adminIdLogado = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // 400 — impede que o Admin remova a si mesmo acidentalmente
        if (id == adminIdLogado)
            return BadRequest(new { mensagem = "Você não pode deletar sua própria conta por aqui." });

        // Remove permanentemente o registro do banco
        // Diferente do soft delete — não há como recuperar após o SaveChanges
        _bluxDbContext.Usuarios.Remove(usuario);
        await _bluxDbContext.SaveChangesAsync();

        // 200 OK com mensagem confirmando a remoção permanente
        return Ok(new { mensagem = $"Usuário '{usuario.UsuarioNome}' removido permanentemente." });
    }
}
