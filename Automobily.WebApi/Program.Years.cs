using Automobily.WebApi.Repositories;
using Automobily.Entities;
static partial class Program
{
    internal static void MapYears(this WebApplication app)
    {
        app.MapGet(pattern: "models/{modelId}/years", handler: async (IYearRepository repo, int modelId) =>
        {
            return await repo.GetYearsAsync(modelId);
        });

    }
}