using Microsoft.EntityFrameworkCore;

public class CustomerRepository : BaseRepository, ICustomerRepository
{
    public CustomerRepository(AppDbContext context): base(context){}

    public async Task AddAsync(Customer customer)
    {
        await _context.Customers.AddAsync(customer);
    }

    public async Task<Customer> GetByRefreshTokenAsync(string refreshToken)

    {
        var refresh = await _context.Customers
        .FirstOrDefaultAsync(c => c.RefreshToken == refreshToken);
        return refresh;
    }

    public void Update(Customer customer)
    {
        _context.Customers.Update(customer);
    }

    public async Task<Customer?> GetByEmailAsync(string email)
    {
        var result = await _context.Customers.FirstOrDefaultAsync(c => c.Email == email);

        return result;
    }

    public async Task<IEnumerable<Customer>> ToListAsync()
    {
        var result = await _context.Customers.ToListAsync();

        return result;
    }

    public async Task<Customer?> FindByIdAsync(Guid id)
    {
        var result = await _context.Customers.FindAsync(id);

        return result;
    }

}