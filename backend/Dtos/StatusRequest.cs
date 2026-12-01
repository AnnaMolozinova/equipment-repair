using System.ComponentModel.DataAnnotations;

namespace backend.Dtos;

public class StatusRequest
{
    [Required(ErrorMessage = "Статус обязателен")]
    [RegularExpression("^(New|InProgress|Closed|Cancelled)$",
        ErrorMessage = "Недопустимый статус. Допустимы: New, InProgress, Closed, Cancelled")]
    public string Status { get; set; } = string.Empty;
}