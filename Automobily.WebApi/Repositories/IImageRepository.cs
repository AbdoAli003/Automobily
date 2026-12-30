using Automobily.Entities;

namespace Automobily.WebApi.Repositories;

public interface IImageRepository
{
    Task<string[]?> GetCarImagesUrlAsync(string carId);
    Task<string?> GetMainCarImageAsync(string carId);
    Task<bool> AddCarImagesAsync(string carId, string sellerId, IFormFileCollection files);
}
