using System.ComponentModel.DataAnnotations;


namespace Automobily.Contracts.Authentication;

public class RegisterRequest : IValidatableObject
{
    [Required(ErrorMessage = "الاسم مطلوب.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "يجب ألا يقل الاسم عن 3 أحرف.")]
    public string CustomerName { get; set; } = null!;
    [Required(ErrorMessage = "المحافظة مطلوبة.")]
    public string CustomerCity { get; set; } = null!;
    [Required(ErrorMessage = "كلمة المرور مطلوبة.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "يجب ألا تقل كلمة المرور عن 8 أحرف.")]
    public string Password { get; set; } = null!;
    [EmailAddress(ErrorMessage = "صيغة البريد الإلكتروني غير صحيحة.")]
    public string? Email { get; set; }
    [RegularExpression(@"^(010|011|012|015)[0-9]{8}$", ErrorMessage = "رقم الهاتف يجب أن يتكون من 11 رقمًا ويكون صحيحا.")]
    public string? Phone { get; set; }
    public RegistrationMethod RegistrationMethod { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validation)
    {
        if (RegistrationMethod == RegistrationMethod.Email && string.IsNullOrWhiteSpace(Email))
        {
            yield return new ValidationResult("البريد الإلكتروني مطلوب للتسجيل بالإيميل.",
                new[] { nameof(Email) });
        }

        if (RegistrationMethod == RegistrationMethod.Phone && string.IsNullOrWhiteSpace(Phone))
        {
            yield return new ValidationResult("رقم الهاتف مطلوب للتسجيل.",
                new[] { nameof(Phone) });
        }

    }
}
