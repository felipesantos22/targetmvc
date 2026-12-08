using Target.Domain.Entities;

namespace Target.Application.Services;

public interface ICustomerService
{
    Task<CustomerEntitie?> GetByIdAsync(int id);

    Task<IEnumerable<CustomerEntitie>> GetAllAsync();

    Task AddAsync(CustomerEntitie customerEntitie);

    Task UpdateAsync(CustomerEntitie customerEntitie);

    Task DeleteAsync(int id);
}