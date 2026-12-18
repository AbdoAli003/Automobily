using Automobily.Entities;
using Automobily.Contracts;
using Automobily.Contracts.CarOptions;

namespace Automobily.WebApi.Repositories;

public interface IBrandRepository
{
    Task<List<BrandOption>> GetBrandOptionsAsync();
}
