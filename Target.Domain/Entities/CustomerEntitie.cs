namespace Target.Domain.Entities;

public class CustomerEntitie
{
    public int Id { get; set; }
    
    public string Name { get; set; } = string.Empty;

    public ICollection<ProductEntitie> Product { get; set; }
        = new List<ProductEntitie>();
}