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
        var refresh = await _context.Customers.FindAsync(refreshToken);
        return refresh;
    }

    public void Update(Customer customer)
    {
        _context.Customers.Update(customer);
    }

    public async Task<Customer> GetByEmailAsync(string email)
    {
        var search = await _context.Customers.FindAsync(email);

        return search;
    }

    /*public async Task GetByPhoneAsync(string phoneNumber)
    {
        await _context.Customers.FindAsync(phoneNumber);
    }*/
}