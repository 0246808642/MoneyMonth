using System.ComponentModel.DataAnnotations;

namespace MoneyMonth.Application.DTOs;

public class AccountFormDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O nome é obrigatório")]
    [StringLength(50)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "O saldo é obrigatório")]
    public decimal Balance { get; set; }
}
