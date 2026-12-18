using Automobily.WebApi.Repositories;
using Automobily.Entities;
static partial class Program
{
    internal static async Task MapCars(this WebApplication app)
    {
        app.MapGet(pattern: "/cars", handler: async (ICarRepository repo) =>
        {
            return await repo.GetCarsAsync();
        });
        /*app.MapGet(pattern: "/cars/{brand}", handler: async (ICarRepository repo, string brand) =>
        {
            return (await repo.GetCarsAsync()).Where(car =>
                string.Equals(car.CarBrandEn, brand, StringComparison.InvariantCultureIgnoreCase));
        });
        app.MapGet(pattern: "/cars/{brand}/{model}", handler: async (ICarRepository repo, string brand, string model) =>
        {
            return (await repo.GetCarsAsync()).Where(car =>
                (string.Equals(car.CarBrandEn, brand, StringComparison.InvariantCultureIgnoreCase))
                && (string.Equals(car.CarModelEn, model, StringComparison.InvariantCultureIgnoreCase)));
        });
        app.MapGet(pattern: "/cars/{brand}/{model}/{year}", handler: async (ICarRepository repo, string brand, string model, string year) =>
        {
            return (await repo.GetCarsAsync()).Where(car =>
                (string.Equals(car.CarBrandEn, brand, StringComparison.InvariantCultureIgnoreCase))
                && (string.Equals(car.CarModelEn, model, StringComparison.InvariantCultureIgnoreCase))
                && (string.Equals(car.CarYear, year)));
        });
        */
        app.MapGet(pattern: "cars/search",
            handler: async (ICarRepository repo, int brandId, int? modelId, string? year) =>
        {
            return (await repo.GetCarsAsync(brandId, modelId, year));
        });

        app.MapGet(pattern: "cars/{carId}",
    handler: async (ICarRepository repo, string carId) =>
    {
        return (await repo.GetCarAsync(carId));
    });

    }
}