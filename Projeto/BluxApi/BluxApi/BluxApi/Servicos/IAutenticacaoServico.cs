using BluxApi.DTOs;

namespace BluxApi.Servicos;

/// <summary>
/// Contrato do serviço de autenticação.
/// Define as operações disponíveis para registro e login de usuários.
/// A interface desacopla o controller da implementação concreta —
/// facilita testes unitários e troca de implementação sem afetar o restante do sistema.
/// </summary>
public interface IAutenticacaoServico
{
    /// <summary>
    /// Cadastra um novo usuário comum (Role = "User").
    /// Retorna um token JWT para o usuário já sair autenticado após o registro.
    /// </summary>
    Task<ResultadoServico<AuthResponseDTO>> CadastrarAsync(RegistroUsuarioDTO dto);

    /// <summary>
    /// Cadastra um novo usuário administrador (Role = "Admin").
    /// Só deve ser chamado por endpoints protegidos com [Authorize(Roles = "Admin")].
    /// </summary>
    Task<ResultadoServico<AuthResponseDTO>> CadastrarAdminAsync(RegistroUsuarioDTO dto);

    /// <summary>
    /// Autentica um usuário existente e retorna um token JWT.
    /// Valida e-mail, senha (BCrypt) e status da conta antes de gerar o token.
    /// </summary>
    Task<ResultadoServico<AuthResponseDTO>> LoginAsync(LoginDTO dto);
}
