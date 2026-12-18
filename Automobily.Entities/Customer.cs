using System.ComponentModel.DataAnnotations;


namespace Automobily.Entities;


public class Customer
{
    [Required]
    public string CustomerId { get; set; } = null!;
    public string CustomerName { get; set; } = null!;
    public string CustomerCity { get; set; } = null!;
    public ICollection<Car> CustomerCars { get; set; } = new List<Car>();
    public string? Phone { get; set; } = "غير محدد";
}