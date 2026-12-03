using System.ComponentModel.DataAnnotations;

namespace GestaoTurmas.Models;

public class Turma
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe o nome da turma.")]
    [StringLength(60, MinimumLength = 3, ErrorMessage = "O nome deve ter entre 3 e 60 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o código da turma.")]
    [RegularExpression("^[A-Za-z0-9-]{2,12}$", ErrorMessage = "Use de 2 a 12 letras, números ou hífen no código.")]
    [StringLength(12)]
    public string Codigo { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a série/etapa.")]
    [StringLength(30, MinimumLength = 2, ErrorMessage = "A série deve ter entre 2 e 30 caracteres.")]
    public string Serie { get; set; } = string.Empty;

    [Required(ErrorMessage = "Selecione o turno.")]
    public string Turno { get; set; } = string.Empty;

    [Range(1, 60, ErrorMessage = "A capacidade deve estar entre 1 e 60 alunos.")]
    public int Capacidade { get; set; } = 30;

    [Range(2020, 2100, ErrorMessage = "Informe um ano letivo válido.")]
    public int AnoLetivo { get; set; } = DateTime.Today.Year;

    //
    public ICollection<Professor> Professores { get; set; } = new List<Professor>();
    public ICollection<Aluno> Alunos { get; set; } = new List<Aluno>();
}
