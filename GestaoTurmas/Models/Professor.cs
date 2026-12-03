using System.ComponentModel.DataAnnotations;

namespace GestaoTurmas.Models;

public class Professor
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe o nome do professor.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "O nome deve ter entre 3 e 100 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o e-mail.")]
    [EmailAddress(ErrorMessage = "Digite um e-mail válido.")]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a área de atuação.")]
    [StringLength(80, MinimumLength = 2, ErrorMessage = "A área deve ter entre 2 e 80 caracteres.")]
    public string AreaAtuacao { get; set; } = string.Empty;

    //
    public ICollection<Turma> Turmas { get; set; } = new List<Turma>();
}
