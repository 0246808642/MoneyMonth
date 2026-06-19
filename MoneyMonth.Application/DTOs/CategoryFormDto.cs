using System.ComponentModel.DataAnnotations;

namespace MoneyMonth.Application.DTOs;

public class CategoryFormDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O nome é obrigatório")]
    [StringLength(50, ErrorMessage = "O nome não pode exceder 50 caracteres")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "A cor é obrigatória")]
    public string Color { get; set; } = "#3b82f6";
}
