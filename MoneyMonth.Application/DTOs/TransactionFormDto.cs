using System.ComponentModel.DataAnnotations;
using MoneyMonth.Domain.Enums;

namespace MoneyMonth.Application.DTOs;

public class TransactionFormDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "A descrição é obrigatória")]
    [StringLength(100)]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "O valor é obrigatório")]
    public decimal Amount { get; set; }

    [Required(ErrorMessage = "A data é obrigatória")]
    public DateTime Date { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "O tipo é obrigatório")]
    public TransactionType Type { get; set; }

    [Required(ErrorMessage = "A categoria é obrigatória")]
    public int CategoryId { get; set; }

    [Required(ErrorMessage = "A conta é obrigatória")]
    public int AccountId { get; set; }
}
