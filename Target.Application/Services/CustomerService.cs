using Target.Domain.Entities;
using Target.Domain.Interfaces;

namespace Target.Application.Services;

public class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IProductRepository _productRepository;

    public CustomerService(
        ICustomerRepository customerRepository,
        IProductRepository productRepository)
    {
        _customerRepository = customerRepository;
        _productRepository = productRepository;
    }

    public async Task<CustomerEntitie?> GetByIdAsync(int id)
    {
        return await _customerRepository.GetByIdAsync(id);
    }

    public async Task<IEnumerable<CustomerEntitie>> GetAllAsync()
    {
        return await _customerRepository.GetAllAsync();
    }

    public async Task<IEnumerable<CustomerEntitie>> SearchAsync(string search)
    {
        throw new NotImplementedException();
    }

    public async Task AddAsync(CustomerEntitie customerEntitie)
    {
        throw new NotImplementedException();
    }

    public async Task UpdateAsync(CustomerEntitie customerEntitie)
    {
        throw new NotImplementedException();
    }

    public async Task DeleteAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<bool> ExistsAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<bool> EmailExistsAsync(string email)
    {
        throw new NotImplementedException();
    }

    public async Task AddProductAsync(
        int customerId,
        int productId)
    {
        var customer = await _customerRepository.GetByIdAsync(customerId);
        var product = await _productRepository.GetByIdAsync(productId);

        if (customer == null)
            throw new Exception("Cliente não encontrado.");

        if (product == null)
            throw new Exception("Produto não encontrado.");

        customer.Product.Add(product);

        await _customerRepository.SaveChangesAsync();
    }

    public async Task RemoveProductAsync(int customerId, int productId)
    {
        throw new NotImplementedException();
    }

    public async Task<IEnumerable<ProductEntitie>> GetProductsAsync(int customerId)
    {
        throw new NotImplementedException();
    }
}