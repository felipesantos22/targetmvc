using Target.Domain.Entities;

namespace Target.Domain.Interfaces;

public interface IProductRepository
{
    Task<ProductEntitie?> GetByIdAsync(int id);
    
    Task<IEnumerable<ProductEntitie>> GetAllAsync();
    
    Task AddAsync(ProductEntitie productEntitie);
    
    Task UpdateAsync(ProductEntitie productEntitie);
    
    Task DeleteAsync(int id);
    
    Task SaveChangesAsync();
}