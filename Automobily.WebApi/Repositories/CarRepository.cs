using Automobily.Data;
using Automobily.Entities;
using Automobily.Contracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;

namespace Automobily.WebApi.Repositories;

public class CarRepository : ICarRepository
{
    private readonly AutomobilyDbContext _db;
    public CarRepository(AutomobilyDbContext db)
    {
        _db = db;
    }
    public async Task<CarDto[]> GetCarsAsync()
    {
        return await _db.Cars
            .Select(c => new CarDto
            {
                CarId = c.CarId,
                CarBrandAr = c.CarBrand.ArabicName,
                CarBrandEn = c.CarBrand.EnglishName,
                CarPrice = c.CarPrice,
                CarKilos = c.CarKilos,
                CarDescription = c.CarDescription,
                CarYear = c.CarYear ?? "",
                IsNegotiable = c.IsNegotiable,
                CarColor = c.Color,
                CarModelAr = c.CarModel.ArabicModel,
                CarModelEn = c.CarModel.EnglishModel,
                TransmissionType = c.TransmissionType,
                SellerId = c.Seller.CustomerId,
                SellerName = c.Seller.CustomerName,
            }).ToArrayAsync();

    }


    public async Task<List<CarDto>> GetCarsAsync(int brandId, int? modelId, string? year)
    {
        var query = _db.Cars
                                 .AsNoTracking()
                                 .Where(c => c.CarBrandId == brandId);

        if (modelId.HasValue)
        {
            query = query.Where(c => c.CarModelId == modelId);
        }

        if (!string.IsNullOrEmpty(year))
        {
            query = query.Where(c => c.CarYear == year);
        }
        return await query
                .Select(c => new CarDto
                {
                    CarId = c.CarId,
                    CarPrice = c.CarPrice,
                    CarBrandAr = c.CarBrand.ArabicName,
                    CarBrandEn = c.CarBrand.EnglishName,
                    CarColor = c.Color,
                    CarDescription = c.CarDescription,
                    CarModelAr = c.CarModel.ArabicModel,
                    CarModelEn = c.CarModel.EnglishModel,
                    CarKilos = c.CarKilos,
                    CarYear = c.CarYear ?? "",
                    IsNegotiable = c.IsNegotiable,
                    SellerId = c.Seller.CustomerId,
                    TransmissionType = c.TransmissionType,
                    SellerName = c.Seller.CustomerName,
                    MainImageUrl = c.CarImages
                        .Where(img => img.IsMain)
                        .Select(img => img.FileName)
                        .FirstOrDefault()
                })
                .ToListAsync();
    }

    public async Task<CarDto?> GetCarAsync(string carId)
    {
        return await _db.Cars
            .AsNoTracking()
            .Where(c => c.CarId == carId)
            .Select(c => new CarDto
            {
                CarId = c.CarId,
                CarPrice = c.CarPrice,
                CarBrandAr = c.CarBrand.ArabicName,
                CarBrandEn = c.CarBrand.EnglishName,
                CarColor = c.Color,
                CarDescription = c.CarDescription,
                CarModelAr = c.CarModel.ArabicModel,
                CarModelEn = c.CarModel.EnglishModel,
                CarKilos = c.CarKilos,
                CarYear = c.CarYear ?? "",
                IsNegotiable = c.IsNegotiable,
                SellerId = c.Seller.CustomerId,
                TransmissionType = c.TransmissionType,
                SellerName = c.Seller.CustomerName,
                MainImageUrl = c.CarImages
                        .Where(img => img.IsMain)
                        .Select(img => img.FileName)
                        .FirstOrDefault()
            }).FirstOrDefaultAsync();
    }

    public async Task<string> AddCarAsync(CarCreateRequest request, string sellerId)
    {
        Car car = new Car
        {
            CarId = Guid.NewGuid().ToString(),
            CarBrandId = request.CarBrandId,
            CarModelId = request.CarModelId,
            CarDescription = request.CarDescription,
            SellerId = sellerId,
            CarYear = request.CarYear,
            Color = request.Color,
            IsNegotiable = request.IsNegotiable,
            CarPrice = request.CarPrice,
            CarKilos = request.Kilos,
            TransmissionType = request.TransmissionType
        };

        _db.Cars.Add(car);
        await _db.SaveChangesAsync();

        return car.CarId;
    }

    public async Task<List<CarDto>> GetCarsBySellerIdAsync(string sellerId)
    {
        return await _db.Cars
            .AsNoTracking()
            .Where(c => c.SellerId == sellerId)
            .Select(c => new CarDto
            {
                CarId = c.CarId,
                CarPrice = c.CarPrice,
                CarBrandAr = c.CarBrand.ArabicName,
                CarBrandEn = c.CarBrand.EnglishName,
                CarColor = c.Color,
                CarDescription = c.CarDescription,
                CarModelAr = c.CarModel.ArabicModel,
                CarModelEn = c.CarModel.EnglishModel,
                CarKilos = c.CarKilos,
                CarYear = c.CarYear ?? "",
                IsNegotiable = c.IsNegotiable,
                SellerId = c.Seller.CustomerId,
                TransmissionType = c.TransmissionType,
                SellerName = c.Seller.CustomerName,
                MainImageUrl = c.CarImages
                .Where(i => i.IsMain)
                .Select(i => i.FileName)
                .FirstOrDefault()
            }).ToListAsync();
    }
}
