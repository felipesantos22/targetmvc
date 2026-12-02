using Microsoft.EntityFrameworkCore;
using Target.Domain.Entities;
using Target.Domain.Interfaces;
using Target.Infrastructure.Data.AppDbContext;

namespace Target.Infrastructure.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _context;

    public ProductRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ProductEntitie?> GetByIdAsync(int id)
    {
        return await _context.Products.FindAsync(id);
    }

    public async Task<IEnumerable<ProductEntitie>> GetAllAsync()
    {
        return await _context.Products.ToListAsync();
    }

    public async Task AddAsync(ProductEntitie productEntitie)
    {
        await _context.Products.AddAsync(productEntitie);
    }

    public Task UpdateAsync(ProductEntitie productEntitie)
    {
        _context.Products.Update(productEntitie);
        return Task.CompletedTask;
    }

    public async Task DeleteAsync(int id)
    {
        var product = await GetByIdAsync(id);

        if (product != null)
        {
            _context.Products.Remove(product);
        }
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}