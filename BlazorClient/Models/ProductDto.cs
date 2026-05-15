using System.ComponentModel.DataAnnotations;

namespace BlazorClient.Models;

public class ProductDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Введите название")]
    [MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введите категорию")]
    [MaxLength(80)]
    [RegularExpression(@"^[^\d]+$", ErrorMessage = "Категория не должна содержать цифры")]
    public string Category { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введите цену")]
    [Range(0.01, 1_000_000, ErrorMessage = "Цена должна быть больше 0")]
    public decimal? Price { get; set; }

    [Required(ErrorMessage = "Введите количество")]
    [Range(1, 100_000, ErrorMessage = "Количество должно быть больше 0")]
    public int? Stock { get; set; }

    [Required(ErrorMessage = "Введите описание")]
    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;
}
