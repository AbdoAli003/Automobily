using Automobily.Data;
using Automobily.Contracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;

namespace Automobily.WebApi.Repositories;

public class ImageRepository : IImageRepository
{
    private readonly AutomobilyDbContext _db;
    public ImageRepository(AutomobilyDbContext db)
    {
        _db = db;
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
}
