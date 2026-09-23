public interface ICustomerRepository
{
    //Task GetByPhoneAsync(string phoneNumber);
    void Update(Customer customer);
    Task<Customer> GetByEmailAsync(string email);
    Task<Customer> GetByRefreshTokenAsync(string refreshToken);
    Task AddAsync(Customer customer);  
}