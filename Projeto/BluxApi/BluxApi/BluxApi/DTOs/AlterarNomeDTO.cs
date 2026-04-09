using System.ComponentModel.DataAnnotations;

namespace BluxApi.DTOs;

/// <summary>
/// DTO de requisição para alteração do nome do usuário.
/// Usado no endpoint PATCH /api/admin/usuarios/{id}/nome
/// </summary>
public class AlterarNomeDTO
{
    /// <summary>
    /// Novo nome completo do usuário.
    /// Validado pelo modelo antes de chegar no controller.
    /// </summary>
    [Required(ErrorMessage = "O nome é obrigatório")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "O nome deve ter entre 2 e 100 caracteres")]
    public string NovoNome { get; set; } = string.Empty;
}
