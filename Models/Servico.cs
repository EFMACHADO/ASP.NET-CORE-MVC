using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestaoEmpregados.Models;

public class Servico
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O serviço é obrigatório.")]
    [StringLength(100, ErrorMessage = "O serviço não pode exceder 100 caracteres.")]
    [Display(Name = "Serviço")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "O valor/hora é obrigatório.")]
    [Range(typeof(decimal), "0.01", "999999.99", ErrorMessage = "Introduza um valor/hora válido.")]
    [Column(TypeName = "decimal(18,2)")]
    [Display(Name = "Valor/hora")]
    [DisplayFormat(DataFormatString = "{0:N2} €", ApplyFormatInEditMode = false)]
    public decimal ValorHora { get; set; }

    [Display(Name = "Activo")]
    public bool Activo { get; set; } = true;
}
