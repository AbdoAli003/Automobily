using System.ComponentModel.DataAnnotations;

namespace Automobily.Entities;

public class Car
{
    [Required]
    public string CarId { get; set; } = null!;
    public ICollection<CarImage> CarImages { get; set; } = new List<CarImage>();
    public string SellerId { get; set; } = null!;
    public Customer Seller { get; set; } = null!;
    public int CarBrandId { get; set; }
    public CarBrand CarBrand { get; set; } = null!;
    public int? CarModelId { get; set; }
    public CarModel? CarModel { get; set; } = null!;
    public string? CarDescription { get; set; }
    public string Color { get; set; } = null!;
    public int CarPrice { get; set; } 
    public int CarKilos { get; set; } 
    public bool IsNegotiable { get; set; }
    public string TransmissionType { get; set; } = null!;
    public string? CarYear { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime ExpiresAt { get; set; }
    public bool IsSold { get; set; }
    public DateTime? SoldAt { get; set; }
}