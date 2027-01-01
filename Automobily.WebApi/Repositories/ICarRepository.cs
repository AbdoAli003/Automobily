using Automobily.Entities;
using Automobily.Contracts;

namespace Automobily.WebApi.Repositories;

public interface ICarRepository
{
    Task<CarDto[]> GetCarsAsync();
    Task<List<CarDto>> GetCarsAsync(int brandId, int? modelId, string? year);
    Task<CarDto?> GetCarAsync(string carId);
    Task<List<CarDto>> GetCarsBySellerIdAsync(string sellerId);
    Task<string> AddCarAsync(CarCreateRequest request, string sellerId);
    Task<bool> MarkAsSoldAsync(string carId, string sellerId);
    Task<bool> RenewCarAsync(string carId, string sellerId);
}