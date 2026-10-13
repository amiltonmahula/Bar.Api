using System.Net.Http.Headers;
using Microsoft.EntityFrameworkCore;

public class ProductRepository : BaseRepository, IProductRepository
{
    public ProductRepository(AppDbContext context) : base(context) {}

    public async Task<IEnumerable<Product>> ListAsync()
    {
        var products = await _context.Products.ToListAsync();

        return products;
    }

    public async Task AddAsync(Product product)
    {
        await _context.Products.AddAsync(product);
    }

    public async Task<Product?> FindByIdAsync(Guid id)
    {
        return await _context.Products.FindAsync(id);
    }

    public void Update(Product product)
    {
        _context.Products.Update(product);
    }

}