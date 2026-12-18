using Automobily.Contracts.CarOptions;
using Automobily.Entities;
using Microsoft.EntityFrameworkCore.Scaffolding;

namespace Automobily.WebApi.Repositories;

public interface IModelRepository
{
    Task<List<ModelOption>?> GetModelOptionsAsync(int brandId); 
}
