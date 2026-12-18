using Automobily.WebApi.Repositories;
using Automobily.Entities;
static partial class Program
{
    internal static void MapBrands(this WebApplication app)
    {
        app.MapGet(pattern: "brands", handler: async (IBrandRepository repo)  =>
        {
            return await repo.GetBrandOptionsAsync();
        });

    }
}