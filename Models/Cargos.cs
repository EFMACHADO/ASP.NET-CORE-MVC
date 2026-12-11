using System.ComponentModel.DataAnnotations;

namespace GestaoEmpregados.Models;

public class Cargo
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O cargo é obrigatório.")]
    [StringLength(100, ErrorMessage = "O cargo não pode exceder 100 caracteres.")]
    [Display(Name = "Cargo")]
    public string Nome { get; set; } = string.Empty;

    [Display(Name = "Activo")]
    public bool Activo { get; set; } = true;
}