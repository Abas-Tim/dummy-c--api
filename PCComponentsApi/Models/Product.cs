using System.ComponentModel.DataAnnotations;

namespace PCComponentsApi.Models;

public class Product
{
    public int Id { get; set; }
    
    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;
    
    [StringLength(1000)]
    public string? Description { get; set; }
    
    [Required]
    public decimal Price { get; set; }
    
    [Required]
    public int StockQuantity { get; set; }
    
    [StringLength(100)]
    public string? SKU { get; set; }
    
    [StringLength(200)]
    public string? ImageUrl { get; set; }
    
    public int CategoryId { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public DateTime? UpdatedAt { get; set; }
    
    // Navigation properties
    public virtual Category? Category { get; set; }
}

public class CreateProductRequest
{
    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;
    
    [StringLength(1000)]
    public string? Description { get; set; }
    
    [Required]
    public decimal Price { get; set; }
    
    [Required]
    public int StockQuantity { get; set; }
    
    [StringLength(100)]
    public string? SKU { get; set; }
    
    [StringLength(200)]
    public string? ImageUrl { get; set; }
    
    [Required]
    public int CategoryId { get; set; }
}

public class UpdateProductRequest
{
    [StringLength(200)]
    public string? Name { get; set; }
    
    [StringLength(1000)]
    public string? Description { get; set; }
    
    public decimal? Price { get; set; }
    
    public int? StockQuantity { get; set; }
    
    [StringLength(100)]
    public string? SKU { get; set; }
    
    [StringLength(200)]
    public string? ImageUrl { get; set; }
    
    public int? CategoryId { get; set; }
}

public class ProductDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public string? SKU { get; set; }
    public string? ImageUrl { get; set; }
    public int CategoryId { get; set; }
    public string? CategoryName { get; set; }
    public DateTime CreatedAt { get; set; }
}
