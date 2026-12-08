using Target.Domain.Entities;
using Target.Domain.Interfaces;

namespace Target.Application.Services;

public class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _repository;

    public CustomerService(ICustomerRepository repository)
    {
        _repository = repository;
    }

    public async Task<CustomerEntitie?> GetByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task<IEnumerable<CustomerEntitie>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task AddAsync(CustomerEntitie customerEntitie)
    {
        if (string.IsNullOrWhiteSpace(customerEntitie.Name))
            throw new Exception("Customer name is required.");

        await _repository.AddAsync(customerEntitie);
        await _repository.SaveChangesAsync();
    }

    public async Task UpdateAsync(CustomerEntitie customerEntitie)
    {
        var existingCustomerEntitie = await _repository.GetByIdAsync(customerEntitie.Id);

        if (existingCustomerEntitie == null)
            throw new Exception("Customer not found.");

        existingCustomerEntitie.Name = customerEntitie.Name;

        await _repository.UpdateAsync(existingCustomerEntitie);
        await _repository.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var customerEntitie = await _repository.GetByIdAsync(id);

        if (customerEntitie == null)
            throw new Exception("Product not found.");

        await _repository.DeleteAsync(id);
        await _repository.SaveChangesAsync();
    }
}