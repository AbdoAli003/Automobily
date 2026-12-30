
namespace Automobily.Entities;

public class CarModel
{
    public int CarModelId { get; set; }
    public string EnglishModel { get; set; } = null!;
    public string ArabicModel { get; set; } = null!;
    public int CarBrandId { get; set; }
    public int? YearFrom { get; set; }
    public int? YearTo { get; set; }
    public CarBrand CarBrand { get; set; } = null!;
    public ICollection<Car> Cars { get; set; } = new List<Car>();
}
