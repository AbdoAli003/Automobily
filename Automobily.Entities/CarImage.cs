using System.ComponentModel.DataAnnotations;

namespace Automobily.Entities;


public class CarImage
{
    [Required]
    public string CarImageId { get; set; } = null!;
    public string FileName { get; set; } = null!;
    public bool IsMain { get; set; }
    public string CarId { get; set; } = null!;
    public Car Car { get; set; } = null!; 
}
