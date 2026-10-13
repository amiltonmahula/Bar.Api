public interface ICustomerRepository
{
    void Update(Customer customer);
    Task<Customer?> GetByEmailAsync(string email);
    Task<Customer> GetByRefreshTokenAsync(string refreshToken);
    Task AddAsync(Customer customer);
    Task<IEnumerable<Customer>> ToListAsync();   
    Task<Customer?> FindByIdAsync(Guid id);

    //Task UpdatePhoto(string photo);
}