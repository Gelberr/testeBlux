using BluxApi.DTOs;
using BluxApi.Infraestrutura.Data_Context;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BluxApi.Controllers;

/// <summary>
/// Controller responsável pelo gerenciamento do próprio usuário autenticado.
/// Permite consultar perfil, atualizar dados, alterar senha e desativar a conta.
/// Todos os endpoints operam sobre o usuário do token JWT — não há acesso a dados de terceiros.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize] // Todos os endpoints exigem autenticação
public class UsuariosController : ControllerBase
{
    // Instância do contexto do banco de dados injetada via construtor (Injeção de Dependência)
    private readonly BluxDbContext _bluxDbContext;

    /// <summary>
    /// Construtor — o ASP.NET injeta automaticamente o BluxDbContext
    /// registrado no Program.cs via AddDbContext.
    /// </summary>
    public UsuariosController(BluxDbContext context)
    {
        _bluxDbContext = context;
    }

    // ─────────────────────────────────────────
    // Método auxiliar privado
    // Lê o ID do usuário logado diretamente do token JWT
    // ClaimTypes.NameIdentifier é a claim padrão que armazena o ID do usuário no token
    // O ! suprime o aviso de null — a claim sempre existe se o usuário está autenticado
    // ─────────────────────────────────────────
    private int GetUsuarioIdDoToken() =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // ─────────────────────────────────────────
    // GET api/usuarios/meu-perfil
    // Retorna os dados do usuário logado
    // ─────────────────────────────────────────

    /// <summary>
    /// Retorna os dados do usuário autenticado.
    /// O ID é extraído do token JWT — não é necessário passar na rota.
    /// </summary>
    [HttpGet("meu-perfil")]
    public async Task<IActionResult> MeuPerfil()
    {
        // Extrai o ID do usuário logado a partir das claims do token JWT
        var id = GetUsuarioIdDoToken();

        // Busca o usuário pelo ID e projeta direto para o DTO
        // AsNoTracking não é necessário aqui pois FindAsync já é eficiente por PK,
        // mas o Select() com Where() evita carregar campos sensíveis como UsuarioSenha
        var usuario = await _bluxDbContext.Usuarios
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
            .FirstOrDefaultAsync();

        // 404 — situação improvável mas tratada por segurança
        // (o token é válido mas o usuário foi removido do banco)
        if (usuario is null)
            return NotFound(new { mensagem = "Usuário não encontrado." });

        // 200 OK com os dados do perfil
        return Ok(usuario);
    }

    // ─────────────────────────────────────────
    // PUT api/usuarios/meu-perfil
    // Atualiza nome e e-mail do usuário logado
    // ─────────────────────────────────────────

    /// <summary>
    /// Atualiza nome e e-mail do usuário autenticado.
    /// Valida duplicidade de e-mail antes de salvar.
    /// </summary>
    [HttpPut("meu-perfil")]
    public async Task<IActionResult> AtualizarPerfil([FromBody] AtualizarUsuarioDTO dto)
    {
        // Extrai o ID do usuário logado a partir das claims do token JWT
        var id = GetUsuarioIdDoToken();

        // FindAsync busca pela chave primária — mais eficiente que FirstOrDefaultAsync
        // Retorna a entidade rastreada pelo EF Core (sem AsNoTracking) para permitir update
        var usuario = await _bluxDbContext.Usuarios.FindAsync(id);

        // 404 — situação improvável mas tratada por segurança
        if (usuario is null)
            return NotFound(new { mensagem = "Usuário não encontrado." });

        // ── Validação: E-mail duplicado ───────────────────────────
        // Verifica se o novo e-mail já pertence a outro usuário
        // u.UsuarioId != id garante que o usuário pode manter seu próprio e-mail sem conflito
        var emailEmUso = await _bluxDbContext.Usuarios
            .AnyAsync(u => u.UsuarioEmail == dto.UsuarioEmail.ToLower()
                        && u.UsuarioId != id);

        // 409 Conflict — e-mail já cadastrado por outro usuário
        if (emailEmUso)
            return Conflict(new { mensagem = "Este e-mail já está em uso." });

        // Atualiza os campos com Trim() e ToLower() para normalizar os dados
        // O EF Core detecta as mudanças via change tracking e gera o UPDATE correto
        usuario.UsuarioNome = dto.UsuarioNome.Trim();
        usuario.UsuarioEmail = dto.UsuarioEmail.ToLower().Trim();

        // Persiste as alterações no banco
        await _bluxDbContext.SaveChangesAsync();

        // 200 OK com mensagem de confirmação
        return Ok(new { mensagem = "Perfil atualizado com sucesso." });
    }

    // ─────────────────────────────────────────
    // PATCH api/usuarios/alterar-senha
    // Altera a senha do usuário logado
    // ─────────────────────────────────────────

    /// <summary>
    /// Altera a senha do usuário autenticado.
    /// Exige a senha atual para confirmar a identidade antes de trocar.
    /// A nova senha é armazenada com hash BCrypt.
    /// </summary>
    [HttpPatch("alterar-senha")]
    public async Task<IActionResult> AlterarSenha([FromBody] UsuarioAlterarSenhaDTO dto)
    {
        // Extrai o ID do usuário logado a partir das claims do token JWT
        var id = GetUsuarioIdDoToken();

        // FindAsync busca pela chave primária com rastreamento para permitir update
        var usuario = await _bluxDbContext.Usuarios.FindAsync(id);

        // 404 — situação improvável mas tratada por segurança
        if (usuario is null)
            return NotFound(new { mensagem = "Usuário não encontrado." });

        // ── Validação: Senha atual ────────────────────────────────
        // BCrypt.Verify compara a senha digitada com o hash armazenado no banco
        // Nunca compara texto puro — o hash é unidirecional
        if (!BCrypt.Net.BCrypt.Verify(dto.UsuarioSenhaAtual, usuario.UsuarioSenha))
            return BadRequest(new { mensagem = "Senha atual incorreta." });

        // Gera novo hash BCrypt para a nova senha
        // HashPassword aplica salt automático — nunca armazenamos senha em texto puro
        usuario.UsuarioSenha = BCrypt.Net.BCrypt.HashPassword(dto.NovaSenha);

        // Persiste as alterações no banco
        await _bluxDbContext.SaveChangesAsync();

        // 200 OK com mensagem de confirmação
        return Ok(new { mensagem = "Senha alterada com sucesso." });
    }

    // ─────────────────────────────────────────
    // DELETE api/usuarios/minha-conta
    // Soft delete — desativa a conta do usuário logado
    // ─────────────────────────────────────────

    /// <summary>
    /// Desativa a conta do usuário autenticado (soft delete).
    /// O registro não é removido do banco — apenas marcado como Inativo.
    /// </summary>
    [HttpDelete("minha-conta")]
    public async Task<IActionResult> DesativarConta()
    {
        // Extrai o ID do usuário logado a partir das claims do token JWT
        var id = GetUsuarioIdDoToken();

        // FindAsync busca pela chave primária com rastreamento para permitir update
        var usuario = await _bluxDbContext.Usuarios.FindAsync(id);

        // 404 — situação improvável mas tratada por segurança
        if (usuario is null)
            return NotFound(new { mensagem = "Usuário não encontrado." });

        // 400 — evita operação desnecessária se a conta já está inativa
        if (usuario.UsuarioStatus == Models_Domain.Enums.StatusGenerico.Inativo)
            return BadRequest(new { mensagem = "A conta já está inativa." });

        // ── Soft Delete ───────────────────────────────────────────
        // Não remove o registro do banco — apenas muda o status para Inativo
        // Preserva o histórico e permite reativação futura pelo Admin
        usuario.UsuarioStatus = Models_Domain.Enums.StatusGenerico.Inativo;

        // Persiste as alterações no banco
        await _bluxDbContext.SaveChangesAsync();

        // 200 OK com mensagem de confirmação
        return Ok(new { mensagem = "Conta desativada com sucesso." });
    }
}
