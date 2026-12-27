using System.ComponentModel.DataAnnotations;

namespace StoreApi.DTOs;

public class ServiceDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
}

// Used for both create and update
public class ServiceRequestDto
{
    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;
    [StringLength(500)]
    public string? Description { get; set; }
    [Range(0.01, 1000000)]
    public decimal Price { get; set; }
}
