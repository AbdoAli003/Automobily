using Automobily.Contracts;
using Automobily.Contracts.CarOptions;
using Automobily.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;

namespace Automobily.WebApi.Repositories;

public class YearRepository : IYearRepository
{
    private readonly AutomobilyDbContext _db;
    public YearRepository(AutomobilyDbContext db)
    {
        _db = db;
    }
    public async Task<List<string>> GetYearsAsync(int modelId)
    {
        return await _db.Cars
            .AsNoTracking()
            .OrderBy(c => c.CarModelId == modelId && !string.IsNullOrEmpty(c.CarYear))
            .Select(c => c.CarYear!)
            .Distinct()
            .OrderByDescending(y => y)
            .ToListAsync();
    }
}
