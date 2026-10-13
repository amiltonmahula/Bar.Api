public interface IProductRepository
{
    Task<IEnumerable<Product>> ListAsync();

    Task AddAsync(Product product);

    Task<Product?> FindByIdAsync(Guid id);

    void Update (Product product);

}