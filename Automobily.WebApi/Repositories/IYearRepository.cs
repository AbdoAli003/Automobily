namespace Automobily.WebApi.Repositories;

public interface IYearRepository
{
    Task<List<string>> GetYearsAsync(int modelId);
}
