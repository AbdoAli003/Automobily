using Automobily.Contracts;
using Automobily.Contracts.CarOptions;
using Automobily.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;

namespace Automobily.WebApi.Repositories;

public class BrandRepository : IBrandRepository
{
    private readonly AutomobilyDbContext _db;
    public BrandRepository(AutomobilyDbContext db)
    {
        _db = db;
    }
    public async Task<List<BrandOption>> GetBrandOptionsAsync()
    {
        return await _db.CarBrands
            .AsNoTracking()
            .OrderBy(b => b.EnglishName)
            .Select(b => new BrandOption
            {
                CarBrandId = b.CarBrandId,
                ArabicName = b.ArabicName,
                EnglishName = b.EnglishName
            }).ToListAsync();
    }
}
