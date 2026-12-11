using System.ComponentModel.DataAnnotations;

namespace EmployeesManagement.Models
{
   public class Function
   {
    public int Id { get; set; }

    [Required(ErrorMessage = "O cargo é obrigatório.")]
    [StringLength(100)]
    public string Cargo { get; set; } = string.Empty;

    [Required(ErrorMessage = "É obrigatorio escolher se esta ativo ou não.")]
    [StringLength(100)]
    public check Ativo { get; set; } = string.Empty;
  }
}