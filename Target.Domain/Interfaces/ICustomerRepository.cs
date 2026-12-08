using Target.Domain.Entities;

namespace Target.Domain.Interfaces;

public interface ICustomerRepository
{
    Task<CustomerEntitie?> GetByIdAsync(int id);
    
    Task<IEnumerable<CustomerEntitie>> GetAllAsync();
    
    Task AddAsync(CustomerEntitie customerEntitie);
    
    Task UpdateAsync(CustomerEntitie customerEntitie);
    
    Task DeleteAsync(int id);
    
    Task SaveChangesAsync();
}