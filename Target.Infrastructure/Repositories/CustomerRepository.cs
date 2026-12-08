using Microsoft.EntityFrameworkCore;
using Target.Domain.Entities;
using Target.Domain.Interfaces;
using Target.Infrastructure.Data.AppDbContext;

namespace Target.Infrastructure.Repositories;

public class CustomerRepository : ICustomerRepository
{
    private readonly AppDbContext _context;

    public CustomerRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<CustomerEntitie?> GetByIdAsync(int id)
    {
        return await _context.Customers.FindAsync(id);
    }

    public async Task<IEnumerable<CustomerEntitie>> GetAllAsync()
    {
        return await _context.Customers.ToListAsync();
    }

    public async Task AddAsync(CustomerEntitie customerEntitie)
    {
        await _context.Customers.AddAsync(customerEntitie);
    }

    public Task UpdateAsync(CustomerEntitie customerEntitie)
    {
        _context.Customers.Update(customerEntitie);
        return Task.CompletedTask;
    }

    public async Task DeleteAsync(int id)
    {
        var customer = await GetByIdAsync(id);

        if (customer != null)
        {
            _context.Customers.Remove(customer);
        }
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}