public interface ICustomerRepository
{
    void Update(Customer customer);
    Task<Customer> GetByEmailAsync(string email);
    Task<Customer> GetByRefreshTokenAsync(string refreshToken);
    Task AddAsync(Customer customer);  
}