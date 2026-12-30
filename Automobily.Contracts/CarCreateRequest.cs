using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;

namespace Automobily.Contracts;

public class CarCreateRequest
{
    [Required(ErrorMessage = "البراند مطلوب.")]
    public int CarBrandId { get; set; }
    [Required(ErrorMessage = "الموديل مطلوب.")]
    public int? CarModelId { get; set; }
    [Required(ErrorMessage = "اختر سنة الصنع.")]
    [CarYear]
    public string? CarYear { get; set; }
    [Required(ErrorMessage = "اختر نوع ناقل الحركة.")]
    public string TransmissionType { get; set; } = null!;
    [Required(ErrorMessage = "اكتب لون العربية.")]
    public string Color { get; set; } = null!;
    [Required(ErrorMessage = "اكتب عدد الكيلومترات.")]
    [Range(0, 2_000_000, ErrorMessage = "ادخل رقما بين 0 و 2,000,000.")]
    public int Kilos { get; set; }
    [Required(ErrorMessage = "اكتب السعر.")]
    [Range(1_000, 100_000_000, ErrorMessage = "ادخل سعرا بين 1000 و 100,000,000.")]
    public int CarPrice { get; set; }
    public bool IsNegotiable { get; set; } = true;
    public string? CarDescription { get; set; }
}
