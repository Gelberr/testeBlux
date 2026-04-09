using BC = BCrypt.Net.BCrypt; // Alias para não repetir o namespace longo
using BluxApi.DTOs;
using BluxApi.Infraestrutura.Data_Context;
using BluxApi.Models_Domain.Entities;
using BluxApi.Models_Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace BluxApi.Servicos;

/// <summary>
/// Implementação concreta do serviço de autenticação.
/// Contém toda a lógica de negócio de registro e login:
/// normalização de dados, validação de duplicidade, hash de senha e geração de JWT.
/// </summary>
public class AutenticacaoServico : IAutenticacaoServico
{
    // Contexto do banco de dados — acessa a tabela de Usuários
    private readonly BluxDbContext _context;

    // Serviço responsável por gerar o token JWT após registro/login
    private readonly ServicosToken _tokenServico;

    /// <summary>
    /// Construtor — injeta o DbContext e o serviço de token via DI.
    /// Ambos devem estar registrados no Program.cs.
    /// </summary>
    public AutenticacaoServico(BluxDbContext context, ServicosToken tokenServico)
    {
        _context = context;
        _tokenServico = tokenServico;
    }

    // ══════════════════════════════════════════════════════════════
    // Métodos públicos da interface
    // Ambos delegam para o método privado centralizado,
    // passando apenas a role como parâmetro diferenciador.
    // Isso elimina duplicação de código (DRY).
    // ══════════════════════════════════════════════════════════════

    /// <summary>
    /// Cadastra usuário comum — delega para CriarUsuarioInternoAsync com Role "User".
    /// </summary>
    public Task<ResultadoServico<AuthResponseDTO>> CadastrarAsync(RegistroUsuarioDTO dto)
        => CriarUsuarioInternoAsync(dto, role: "User");

    /// <summary>
    /// Cadastra administrador — delega para CriarUsuarioInternoAsync com Role "Admin".
    /// </summary>
    public Task<ResultadoServico<AuthResponseDTO>> CadastrarAdminAsync(RegistroUsuarioDTO dto)
        => CriarUsuarioInternoAsync(dto, role: "Admin");

    // ══════════════════════════════════════════════════════════════
    // Método privado centralizado de criação de usuário
    // Usado por CadastrarAsync e CadastrarAdminAsync.
    // A única diferença entre eles é a role atribuída ao novo usuário.
    // ══════════════════════════════════════════════════════════════

    /// <summary>
    /// Lógica interna de criação de usuário — compartilhada entre Cadastrar e CadastrarAdmin.
    /// Centraliza: normalização, validação de duplicidade, hash de senha e geração de token.
    /// </summary>
    private async Task<ResultadoServico<AuthResponseDTO>> CriarUsuarioInternoAsync(
        RegistroUsuarioDTO dto, string role)
    {
        try
        {
            // ── Normalização ──────────────────────────────────────────
            // ToLower() + Trim() garantem consistência no banco
            // Evita duplicatas como "User@Email.com" vs "user@email.com"
            var emailNormalizado = dto.UsuarioEmail.ToLower().Trim();

            // ── Validação: duplicidade de e-mail ─────────────────────
            // AnyAsync é mais eficiente que FirstOrDefaultAsync para checar existência —
            // o banco retorna apenas true/false sem carregar a entidade
            var emailJaExiste = await _context.Usuarios
                .AnyAsync(u => u.UsuarioEmail == emailNormalizado);

            // Retorna erro padronizado via ResultadoServico sem lançar exceção
            if (emailJaExiste)
                return ResultadoServico<AuthResponseDTO>.Erro("E-mail já cadastrado");

            // ── Criação da entidade ───────────────────────────────────
            var novoUsuario = new Usuario
            {
                UsuarioNome = dto.UsuarioNome.Trim(),
                UsuarioEmail = emailNormalizado,                    // sempre salvo normalizado
                UsuarioSenha = BC.HashPassword(dto.UsuarioSenha),  // nunca armazenamos senha em texto puro
                UsuarioRole = role,                               // "User" ou "Admin" — definido pelo chamador, nunca pelo DTO
                UsuarioStatus = StatusGenerico.Ativo,              // todo novo usuário nasce ativo
                DataCadastro = DateTime.UtcNow                    // sempre UTC para consistência
            };

            // Adiciona ao contexto e persiste no banco
            _context.Usuarios.Add(novoUsuario);
            await _context.SaveChangesAsync(); // gera o UsuarioId via identity do banco

            // ── Geração do token ──────────────────────────────────────
            // O usuário já sai autenticado após o cadastro — não precisa fazer login separado
            var token = _tokenServico.GerarToken(novoUsuario);
            return ResultadoServico<AuthResponseDTO>.Ok(token);
        }
        catch (Exception)
        {
            // Race condition — dois cadastros simultâneos com o mesmo e-mail
            return ResultadoServico<AuthResponseDTO>.Erro("Erro inesperado ao criar usuário");
        }

    }

    // ══════════════════════════════════════════════════════════════
    // POST — Login
    // Autentica um usuário existente.
    //
    // Ordem de validação intencional:
    //   1. Busca pelo e-mail
    //   2. Verifica status (antes de checar senha — evita timing attack)
    //   3. Valida a senha com BCrypt
    // ══════════════════════════════════════════════════════════════

    /// <summary>
    /// Autentica o usuário e retorna o token JWT.
    /// Usa mensagem genérica para e-mail/senha inválidos —
    /// evita que um atacante descubra se o e-mail existe no sistema (enumeração).
    /// </summary>
    public async Task<ResultadoServico<AuthResponseDTO>> LoginAsync(LoginDTO dto)
    {
        // ── Normalização ──────────────────────────────────────────
        var emailNormalizado = dto.UsuarioEmail.ToLower().Trim();

        // Busca o usuário pelo e-mail normalizado
        var usuario = await _context.Usuarios
            .FirstOrDefaultAsync(u => u.UsuarioEmail == emailNormalizado);

        // ── Validação: e-mail não encontrado ─────────────────────
        // Mensagem GENÉRICA intencional — não revela se o e-mail existe ou não
        // Isso previne ataques de enumeração de usuários
        if (usuario is null)
            return ResultadoServico<AuthResponseDTO>.Erro("E-mail ou senha inválidos");

        // ── Validação: status da conta ────────────────────────────
        // Verificado ANTES da senha — conta inativa não deve autenticar
        // mesmo que a senha esteja correta
        if (usuario.UsuarioStatus != StatusGenerico.Ativo)
            return ResultadoServico<AuthResponseDTO>.Erro("Usuário inativo. Entre em contato com o suporte.");

        // ── Validação: senha ──────────────────────────────────────
        // BCrypt.Verify compara a senha digitada com o hash armazenado
        // É uma operação computacionalmente custosa por design — dificulta brute force
        var senhaCorreta = BC.Verify(dto.UsuarioSenha, usuario.UsuarioSenha);

        // Mesma mensagem genérica — não revela qual campo está errado
        if (!senhaCorreta)
            return ResultadoServico<AuthResponseDTO>.Erro("E-mail ou senha inválidos");

        // ── Geração do token ──────────────────────────────────────
        // Todas as validações passaram — gera o JWT com as claims do usuário
        var token = _tokenServico.GerarToken(usuario);
        return ResultadoServico<AuthResponseDTO>.Ok(token);
    }
}
