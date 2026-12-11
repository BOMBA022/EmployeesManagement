using System.ComponentModel.DataAnnotations;

namespace EmployeesManagement.Models
{
   public class Function
   {
    public int Id { get; set; }

        [Required(ErrorMessage = "O nome é obrigatório.")]
        [StringLength(100, MinimumLength = 3)]
        public string Servico { get; set; } = string.Empty;

        [Range(1, 100000, ErrorMessage = "O salário deve ser um valor positivo.")]
        public decimal ValorHora { get; set; }

        [EmailAddress(ErrorMessage = "Introduz um endereço de email válido.")]
        public string? Ativo { get; set; }
  }
}