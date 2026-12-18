using System;
using System.Collections.Generic;
using System.Text;

namespace Automobily.Contracts.CarOptions;

public class BrandOption
{
    public int CarBrandId { get; set; }
    public string EnglishName { get; set; } = string.Empty;
    public string ArabicName { get; set; } = string.Empty;
}
