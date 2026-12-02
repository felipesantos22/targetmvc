namespace Target.Domain.Entities;

public class ProductEntitie
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }

    public ICollection<CustomerEntitie> Customer { get; set; }
        = new List<CustomerEntitie>();
}