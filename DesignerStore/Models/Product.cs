using System.ComponentModel.DataAnnotations;

namespace DesignerStore.Models;

public class Product
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Назва товару обов'язкова")]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    [Required]
    public decimal Price { get; set; }

    public string? ImageUrl { get; set; } = string.Empty;
    public List<ProductImage> Images { get; set; } = new();
    public bool IsAvailable { get; set; } = true; 
    public string? Sizes { get; set; } = "S, M, L, XL"; 
    public string? Category { get; set; }
}