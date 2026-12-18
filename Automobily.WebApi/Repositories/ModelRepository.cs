using Automobily.Contracts.CarOptions;
using Automobily.Data;
using Microsoft.EntityFrameworkCore;

namespace Automobily.WebApi.Repositories;

public class ModelRepository : IModelRepository
{
    private readonly AutomobilyDbContext _db;
    public ModelRepository(AutomobilyDbContext db)
    {
        _db = db;
    }
    public async Task<List<ModelOption>?> GetModelOptionsAsync(int brandId)
    {
        return await _db.CarModels
            .AsNoTracking()
            .Where(m => m.CarBrandId == brandId)
            .OrderBy(m => m.EnglishModel)
            .Select(m => new ModelOption
            {
                CarModelId = m.CarModelId,
                EnglishModel = m.EnglishModel,
                ArabicModel = m.ArabicModel
            })
            .ToListAsync();
    }
}
