using Automobily.Data;
using Automobily.Contracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using Automobily.Entities;

namespace Automobily.WebApi.Repositories;

public class ImageRepository : IImageRepository
{
    private readonly AutomobilyDbContext _db;
    private readonly IWebHostEnvironment _env;
    public ImageRepository(AutomobilyDbContext db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
    }
    public async Task<string[]?> GetCarImagesUrlAsync(string carId)
    {
        return await _db.CarImages
            .Where(c => c.CarId == carId)
            .OrderByDescending(c => c.IsMain)
            .Select(c => c.FileName)
            .ToArrayAsync();
    }
    public async Task<string?> GetMainCarImageAsync(string carId)
    {
        return await _db.CarImages
    .Where(c => c.CarId == carId && c.IsMain)
    .Select(c => c.FileName)
    .FirstOrDefaultAsync();
    }
    public async Task<bool> AddCarImagesAsync(string carId, string sellerId, IFormFileCollection files)
    {
        var ownsCar = await _db.Cars.AnyAsync(c => c.CarId == carId && c.SellerId == sellerId);
        if (!ownsCar) return false;

        var hasMain = await _db.CarImages.AnyAsync(c => c.CarId == carId && c.IsMain);

        var folder = Path.Combine(_env.WebRootPath, "car-images", carId);
        Directory.CreateDirectory(folder);

        var images = new List<CarImage>();
        for (int i = 0; i < files.Count; i++)
        {

            var ext = Path.GetExtension(files[i].FileName).ToLowerInvariant();
            var storedName = $"{Guid.NewGuid():N}{ext}";

            await using var stream = File.Create(Path.Combine(folder, storedName));
            await files[i].CopyToAsync(stream);

            images.Add(new CarImage
            {
                CarImageId = Guid.NewGuid().ToString(),
                CarId = carId,
                FileName = $"{carId}/{storedName}",
                IsMain = !hasMain && i == 0
            });

        }
        _db.CarImages.AddRange(images);
        await _db.SaveChangesAsync();
        return true;
    }
}
