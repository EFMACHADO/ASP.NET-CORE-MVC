using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GestaoEmpregados.Models;

public class EmployeeFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O nome próprio é obrigatório.")]
    [StringLength(80)]
    [Display(Name = "Nome próprio")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "O apelido é obrigatório.")]
    [StringLength(80)]
    [Display(Name = "Apelido")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "O email é obrigatório.")]
    [EmailAddress(ErrorMessage = "Indique um endereço de email válido.")]
    [StringLength(256)]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Phone(ErrorMessage = "Indique um número de telefone válido.")]
    [StringLength(30)]
    [Display(Name = "Telefone")]
    public string? PhoneNumber { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Data de contratação")]
    public DateTime HireDate { get; set; } = DateTime.Today;

    [Range(typeof(decimal), "0", "99999999.99", ErrorMessage = "O salário deve ser igual ou superior a zero.")]
    [DataType(DataType.Currency)]
    [Display(Name = "Salário")]
    public decimal Salary { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Selecione um departamento.")]
    [Display(Name = "Departamento")]
    public int DepartmentId { get; set; }

    public IEnumerable<SelectListItem> Departments { get; set; } = [];
}
