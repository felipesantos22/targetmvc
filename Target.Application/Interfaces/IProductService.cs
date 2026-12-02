using Target.Domain.Entities;

namespace Target.Application.Services;

public interface IProductService
{
    Task<ProductEntitie?> GetByIdAsync(int id);

    Task<IEnumerable<ProductEntitie>> GetAllAsync();

    Task AddAsync(ProductEntitie productEntitie);

    Task UpdateAsync(ProductEntitie productEntitie);

    Task DeleteAsync(int id);
}