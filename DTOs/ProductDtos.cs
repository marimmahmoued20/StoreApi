using System.ComponentModel.DataAnnotations;

namespace StoreApi.DTOs;

public class ProductDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int CategoryId { get; set; }
}

// Used for both create and update
public class ProductRequestDto
{
    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;
    [Range(0.01, 1000000)]
    public decimal Price { get; set; }
    [Range(1, int.MaxValue)]
    public int CategoryId { get; set; }
}
