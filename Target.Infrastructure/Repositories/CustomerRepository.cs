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
        return await _context.Customers
            .Include(c => c.Product)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<IEnumerable<CustomerEntitie>> GetAllAsync()
    {
        return await _context.Customers
            .Include(c => c.Product)
            .ToListAsync();
    }

    public async Task AddCustomerAsync(CustomerEntitie customerEntitie)
    {
        await _context.Customers.AddAsync(customerEntitie);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}