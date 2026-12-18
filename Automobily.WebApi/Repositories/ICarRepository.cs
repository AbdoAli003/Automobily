using Automobily.Entities;
using Automobily.Contracts;

namespace Automobily.WebApi.Repositories;

public interface ICarRepository
{
    Task<CarDto[]> GetCarsAsync();
    Task<List<CarDto>> GetCarsAsync(int brandId, int? modelId, string? year);
    Task<CarDto?> GetCarAsync(string carId);
}
