using Target.Domain.Entities;
using Target.Domain.Interfaces;

namespace Target.Application.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _repository;

    public ProductService(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<ProductEntitie?> GetByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task<IEnumerable<ProductEntitie>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task AddAsync(ProductEntitie productEntitie)
    {
        if (string.IsNullOrWhiteSpace(productEntitie.Name))
            throw new Exception("Product name is required.");

        await _repository.AddAsync(productEntitie);
        await _repository.SaveChangesAsync();
    }

    public async Task UpdateAsync(ProductEntitie productEntitie)
    {
        var existingProduct = await _repository.GetByIdAsync(productEntitie.Id);

        if (existingProduct == null)
            throw new Exception("Product not found.");

        existingProduct.Name = productEntitie.Name;
        existingProduct.Price = productEntitie.Price;

        await _repository.UpdateAsync(existingProduct);
        await _repository.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var product = await _repository.GetByIdAsync(id);

        if (product == null)
            throw new Exception("Product not found.");

        await _repository.DeleteAsync(id);
        await _repository.SaveChangesAsync();
    }
}