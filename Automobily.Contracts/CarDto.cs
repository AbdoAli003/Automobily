namespace Automobily.Contracts;

public class CarDto
{
    public string CarId { get; set; } = null!;
    public string CarBrandAr { get; set; } = null!;
    public string CarBrandEn { get; set; } = null!;
    public string CarModelAr { get; set; } = null!;
    public string CarModelEn { get; set; } = null!;
    public string CarColor { get; set; } = null!;
    public string CarYear { get; set; } = null!;
    public int CarKilos { get; set; } 
    public int CarPrice { get; set; }
    public bool IsNegotiable { get; set; } 
    public string? CarDescription{ get; set; }
    public string TransmissionType { get; set; } = null!;
    public string? MainImageUrl { get; set; }
    public string SellerId { get; set; } = null!;
    public string SellerName { get; set; } = null!;
}
