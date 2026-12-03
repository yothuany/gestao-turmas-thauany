using System.ComponentModel.DataAnnotations;

namespace GestaoTurmas.Models;

public class Aluno
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe o nome do aluno.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "O nome deve ter entre 3 e 100 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o e-mail do aluno ou responsável.")]
    [EmailAddress(ErrorMessage = "Digite um e-mail válido.")]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a data de nascimento.")]
    [CustomValidation(typeof(Aluno), nameof(ValidarDataNascimento))]
    public DateTime DataNascimento { get; set; } = DateTime.Today.AddYears(-10);

    [Range(1, int.MaxValue, ErrorMessage = "Selecione a turma do aluno.")]
    //
    public int TurmaId { get; set; }

    public Turma? Turma { get; set; }

    public static ValidationResult? ValidarDataNascimento(DateTime data, ValidationContext context)
    {
        return data.Date > DateTime.Today
            ? new ValidationResult("A data de nascimento não pode ser futura.")
            : ValidationResult.Success;
    }
}
