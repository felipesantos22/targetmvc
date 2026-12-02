using Target.Domain.Entities;

namespace Target.Application.Services;

public interface ICustomerService
{
    // Consultas
    Task<CustomerEntitie?> GetByIdAsync(int id);
    Task<IEnumerable<CustomerEntitie>> GetAllAsync();
    Task<IEnumerable<CustomerEntitie>> SearchAsync(string search);

    // Cadastro
    Task AddAsync(CustomerEntitie customerEntitie);

    // Atualização
    Task UpdateAsync(CustomerEntitie customerEntitie);

    // Exclusão
    Task DeleteAsync(int id);

    // Validação
    Task<bool> ExistsAsync(int id);
    Task<bool> EmailExistsAsync(string email);

    // Relacionamento Customer x Product
    Task AddProductAsync(int customerId, int productId);
    Task RemoveProductAsync(int customerId, int productId);
    Task<IEnumerable<ProductEntitie>> GetProductsAsync(int customerId);
}