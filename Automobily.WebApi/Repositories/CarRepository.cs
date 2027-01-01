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
        var now = DateTime.UtcNow;
        var cars = await _db.Cars
            .Where(c => !c.IsSold && c.ExpiresAt > now)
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
                CarModelAr = c.CarModel!.ArabicModel,
                CarModelEn = c.CarModel.EnglishModel,
                TransmissionType = c.TransmissionType,
                SellerId = c.Seller.CustomerId,
                SellerName = c.Seller.CustomerName,
                CreatedAt = c.CreatedAt,
                ExpiresAt = c.ExpiresAt,
                SoldAt = c.SoldAt,
                IsSold = c.IsSold,
            }).ToArrayAsync();

        SetLifecycle(cars, now);
        return cars;
    }


    public async Task<List<CarDto>> GetCarsAsync(int brandId, int? modelId, string? year)
    {
        var now = DateTime.UtcNow;

        var query = _db.Cars
                                 .AsNoTracking()
                                 .Where(c => c.CarBrandId == brandId && !c.IsSold && c.ExpiresAt > now);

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
                    CarModelAr = c.CarModel!.ArabicModel,
                    CarModelEn = c.CarModel.EnglishModel,
                    CarKilos = c.CarKilos,
                    CarYear = c.CarYear ?? "",
                    IsNegotiable = c.IsNegotiable,
                    SellerId = c.Seller.CustomerId,
                    TransmissionType = c.TransmissionType,
                    SellerName = c.Seller.CustomerName,
                    CreatedAt = c.CreatedAt,
                    ExpiresAt = c.ExpiresAt,
                    SoldAt = c.SoldAt,
                    IsSold = c.IsSold,
                    MainImageUrl = c.CarImages
                        .Where(img => img.IsMain)
                        .Select(img => img.FileName)
                        .FirstOrDefault()
                })
                .ToListAsync();
    }

    public async Task<CarDto?> GetCarAsync(string carId)
    {
        var now = DateTime.UtcNow;

        var car = await _db.Cars
            .AsNoTracking()
            .Where(c => c.CarId == carId && !c.IsSold && c.ExpiresAt > now)
            .Select(c => new CarDto
            {
                CarId = c.CarId,
                CarPrice = c.CarPrice,
                CarBrandAr = c.CarBrand.ArabicName,
                CarBrandEn = c.CarBrand.EnglishName,
                CarColor = c.Color,
                CarDescription = c.CarDescription,
                CarModelAr = c.CarModel!.ArabicModel,
                CarModelEn = c.CarModel.EnglishModel,
                CarKilos = c.CarKilos,
                CarYear = c.CarYear ?? "",
                IsNegotiable = c.IsNegotiable,
                SellerId = c.Seller.CustomerId,
                TransmissionType = c.TransmissionType,
                SellerName = c.Seller.CustomerName,
                CreatedAt = c.CreatedAt,
                ExpiresAt = c.ExpiresAt,
                SoldAt = c.SoldAt,
                IsSold = c.IsSold,
                MainImageUrl = c.CarImages
                        .Where(img => img.IsMain)
                        .Select(img => img.FileName)
                        .FirstOrDefault()
            }).FirstOrDefaultAsync();

        if (car is not null)
            SetLifecycle(car, now);
        return car;
    }

    public async Task<string> AddCarAsync(CarCreateRequest request, string sellerId)
    {
        DateTime now = DateTime.UtcNow;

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
            TransmissionType = request.TransmissionType,
            CreatedAt = now,
            ExpiresAt = now.AddDays(CarListingPolicy.DurationDays),
            IsSold = false,
            SoldAt = null,
        };

        _db.Cars.Add(car);
        await _db.SaveChangesAsync();

        return car.CarId;
    }

    public async Task<List<CarDto>> GetCarsBySellerIdAsync(string sellerId)
    {
        var now = DateTime.UtcNow;

        var cars = await _db.Cars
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
                CarModelAr = c.CarModel!.ArabicModel,
                CarModelEn = c.CarModel.EnglishModel,
                CarKilos = c.CarKilos,
                CarYear = c.CarYear ?? "",
                IsNegotiable = c.IsNegotiable,
                SellerId = c.Seller.CustomerId,
                TransmissionType = c.TransmissionType,
                SellerName = c.Seller.CustomerName,
                CreatedAt = c.CreatedAt,
                ExpiresAt = c.ExpiresAt,
                SoldAt = c.SoldAt,
                IsSold = c.IsSold,
                MainImageUrl = c.CarImages
                .Where(i => i.IsMain)
                .Select(i => i.FileName)
                .FirstOrDefault()
            }).ToListAsync();

        SetLifecycle(cars, now);

        return cars;
    }
    private static void SetLifecycle(CarDto car, DateTime now)
    {
        car.DaysLeft = Math.Max(0, (int)Math.Ceiling((car.ExpiresAt - now).TotalDays));
        car.IsExpired = car.ExpiresAt <= now;
        car.NeedsRenewalPrompt = !car.IsSold && !car.IsExpired && car.DaysLeft <= CarListingPolicy.RenewalRemainderDays;
    }
    private static void SetLifecycle(IEnumerable<CarDto> cars, DateTime now)
    {
        foreach (var car in cars)
        {
            SetLifecycle(car, now);
        }
    }
    public async Task<bool> MarkAsSoldAsync(string carId, string sellerId)
    {
        var car = await _db.Cars.Where(c => c.CarId == carId && c.SellerId == sellerId).FirstOrDefaultAsync();

        if (car == null || car.IsSold)
            return false;

        car.IsSold = true;
        car.SoldAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return true;
    }
    public async Task<bool> RenewCarAsync(string carId, string sellerId)
    {
        var car = await _db.Cars.Where(c => c.CarId == carId && c.SellerId == sellerId).FirstOrDefaultAsync();
        if (car == null || car.IsSold)
            return false;
        car.ExpiresAt = DateTime.UtcNow.AddDays(CarListingPolicy.DurationDays);

        await _db.SaveChangesAsync();
        return true;
    }
}