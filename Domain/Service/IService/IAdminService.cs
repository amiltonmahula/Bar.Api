public interface IAdminService
{ 
    Task<AdminResponse> RegisterAsync(RegisterRequest request);

    Task<IEnumerable<CustomerResponse>> GetAllCustomers();
    
}