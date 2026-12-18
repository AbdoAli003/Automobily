using Automobily.WebApi.Repositories;

namespace Automobily.WebApi;

static partial class Program
{
    internal static void MapModels(this WebApplication app)
    {
        app.MapGet(pattern: "brands/{brandId}/models", handler: async (IModelRepository repo, int brandId) =>
        {
            return await repo.GetModelOptionsAsync(brandId);
        });
    }
}
