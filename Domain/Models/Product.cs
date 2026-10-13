public class Product : EntityBase
{
    public string Name { get; private set; }
    public decimal Price { get; private set; }
    public string? Photo { get; set; }
    public Product(string name, decimal price)
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
        Name = name;
        ValidatePrice(price);
    }

    public void ValidatePrice(decimal price)
    {
        if(price <= 0 )
            throw new ArgumentException("Preço deve ser maior que 0", nameof(price));
        if(price > 999999)
            throw new ArgumentException("Preço elevado", nameof(price));

        Price = price;    
    }
}