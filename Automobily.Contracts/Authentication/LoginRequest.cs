using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Automobily.Contracts.Authentication;

public class LoginRequest
{
    [Required(ErrorMessage = "البريد الإلكتروني أو رقم الهاتف مطلوب.")]
    [JsonPropertyName("email")]
    public string Identifier { get; set; } = string.Empty;
    [Required(ErrorMessage = "كلمة المرور مطلوبة.")]
    public string Password { get; set; } = string.Empty;
}
