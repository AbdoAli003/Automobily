using System;
using System.Collections.Generic;
using System.Text;

namespace Automobily.Entities;

public class CarBrand
{
    public int CarBrandId { get; set; }
    public string EnglishName { get; set; } = null!;
    public string ArabicName { get; set; } = null!;
    public ICollection<Car> Cars { get; set; } = new List<Car>();
    public ICollection<CarModel> CarModels { get; set; } = new List<CarModel>();
}
