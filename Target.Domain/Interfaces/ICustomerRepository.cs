using Target.Domain.Entities;

namespace Target.Domain.Interfaces;

public interface ICustomerRepository
{
    Task<CustomerEntitie?> GetByIdAsync(int id);
    Task<IEnumerable<CustomerEntitie>> GetAllAsync();
    
    Task AddCustomerAsync(CustomerEntitie customerEntitie);
    Task SaveChangesAsync();
}