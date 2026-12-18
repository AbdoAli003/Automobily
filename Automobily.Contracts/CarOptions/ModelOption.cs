using System;
using System.Collections.Generic;
using System.Text;

namespace Automobily.Contracts.CarOptions;

public class ModelOption
{
    public int CarModelId { get; set; }
    public string EnglishModel { get; set; } = string.Empty;
    public string ArabicModel { get; set; } = string.Empty;
}
