using BluxApi.DTOs;
using BluxApi.Servicos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BluxApi.Controllers;

/// <summary>
/// Controller responsável pela autenticação e registro de usuários no sistema.
/// Fornece endpoints públicos para cadastro e login, além de endpoint restrito
/// para criação de usuários com perfil Admin.
/// Não requer autenticação por padrão — o [Authorize] é aplicado individualmente.
/// </summary>
[Route("api/[controller]")]
[ApiController]
public class AutenticacaoController : ControllerBase
{
    // Serviço de autenticação injetado via construtor (Injeção de Dependência)
    // Toda a lógica de negócio (hash, validação, geração de JWT) está encapsulada aqui
    private readonly IAutenticacaoServico _autenticacaoServico;

    /// <summary>
    /// Construtor — o ASP.NET injeta automaticamente o IAutenticacaoServico
    /// registrado no Program.cs via AddScoped/AddTransient/AddSingleton.
    /// </summary>
    public AutenticacaoController(IAutenticacaoServico autenticacaoServico)
    {
        _autenticacaoServico = autenticacaoServico;
    }

    // ══════════════════════════════════════════════════════════════
    // POST api/autenticacao/cadastrar
    // Cadastra um novo usuário comum no sistema.
    // Endpoint público — não exige autenticação.
    //
    // Validações realizadas (no serviço):
    //   1. E-mail não pode estar em uso
    //   2. Dados obrigatórios devem ser preenchidos
    //
    // Retorna 201 Created com os dados do usuário criado.
    // ══════════════════════════════════════════════════════════════

    /// <summary>
    /// Cadastra um novo usuário comum no sistema.
    /// Endpoint público — não exige autenticação.
    /// </summary>
    [HttpPost("cadastrar")]
    public async Task<IActionResult> CadastrarUsuario([FromBody] RegistroUsuarioDTO registroDto)
    {
        // Delega toda a lógica ao serviço de autenticação
        // O serviço retorna um objeto de resultado padronizado com Sucesso, Mensagem e Dados
        var resultado = await _autenticacaoServico.CadastrarAsync(registroDto);

        // 400 Bad Request — cadastro falhou (ex: e-mail duplicado, dados inválidos)
        if (!resultado.Sucesso)
            return BadRequest(new { mensagem = resultado.Mensagem });

        // 201 Created com os dados do usuário cadastrado
        // CreatedAtAction adiciona o header Location apontando para este próprio endpoint
        return CreatedAtAction(nameof(CadastrarUsuario), resultado.Dados);
    }

    // ══════════════════════════════════════════════════════════════
    // POST api/autenticacao/cadastrar-admin
    // Cadastra um novo usuário com perfil Admin.
    // Restrito a usuários já autenticados com perfil Admin.
    //
    // Validações realizadas (no serviço):
    //   1. E-mail não pode estar em uso
    //   2. Dados obrigatórios devem ser preenchidos
    //
    // Retorna 201 Created com os dados do Admin criado.
    // ══════════════════════════════════════════════════════════════

    /// <summary>
    /// Cadastra um novo usuário com perfil Admin.
    /// Restrito a usuários autenticados com perfil Admin — somente Admin cria Admin.
    /// </summary>
    [HttpPost("cadastrar-admin")]
    [Authorize(Roles = "Admin")] // 🔒 Somente Admin autenticado pode criar outro Admin
    public async Task<IActionResult> CadastrarAdmin([FromBody] RegistroUsuarioDTO registroDto)
    {
        // Delega toda a lógica ao serviço — fluxo idêntico ao cadastro comum,
        // mas o serviço atribui o Role "Admin" ao novo usuário
        var resultado = await _autenticacaoServico.CadastrarAdminAsync(registroDto);

        // 400 Bad Request — cadastro falhou (ex: e-mail duplicado, dados inválidos)
        if (!resultado.Sucesso)
            return BadRequest(new { mensagem = resultado.Mensagem });

        // 201 Created com os dados do Admin cadastrado
        return CreatedAtAction(nameof(CadastrarAdmin), resultado.Dados);
    }

    // ══════════════════════════════════════════════════════════════
    // POST api/autenticacao/login
    // Autentica um usuário existente e retorna o token JWT.
    // Endpoint público — não exige autenticação.
    //
    // Validações realizadas (no serviço):
    //   1. E-mail deve existir no banco
    //   2. Senha deve corresponder ao hash armazenado (BCrypt.Verify)
    //   3. Conta deve estar ativa
    //
    // Retorna 200 OK com o token JWT para uso nas próximas requisições.
    // ══════════════════════════════════════════════════════════════

    /// <summary>
    /// Autentica um usuário e retorna o token JWT.
    /// O token deve ser enviado no header Authorization: Bearer {token}
    /// em todas as requisições que exigem autenticação.
    /// </summary>
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDTO loginDto)
    {
        // Delega toda a lógica ao serviço de autenticação
        // O serviço valida e-mail, senha (BCrypt) e status da conta
        // e gera o token JWT com as claims do usuário (Id, Role, etc.)
        var resultado = await _autenticacaoServico.LoginAsync(loginDto);

        // 401 Unauthorized — credenciais inválidas ou conta inativa
        if (!resultado.Sucesso)
            return Unauthorized(new { mensagem = resultado.Mensagem });

        // 200 OK com o token JWT e dados do usuário autenticado
        return Ok(resultado.Dados);
    }
}
