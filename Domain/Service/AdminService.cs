using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;
public class AdminService : IAdminService
{
    private readonly ICustomerRepository _repo;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IConfiguration _config;
    public AdminService(ICustomerRepository repo, IUnitOfWork unitOfWork, IConfiguration config)
    {
        _repo = repo;
        _unitOfWork = unitOfWork;
        _config = config;
    }


    public async Task<IEnumerable<CustomerResponse>> GetAllCustomers()
    {
        
        var result = await _repo.ToListAsync();

        return result.Select(c => new CustomerResponse
        {
            Id = c.Id,
            FullName = c.FullName,
            Email = c.Email,
            IsActive = c.IsActive,
            Role = c.Role,
            Sexo = c.Sexo 
        });
    }

    public async Task<AdminResponse> RegisterAsync(RegisterRequest request)
    {
        if(await _repo.GetByEmailAsync(request.Email)!= null) throw new Exception("Email já cadastrado");
        
        var customers = new Customer
        {
            Id = Guid.NewGuid(),
            FullName = request.FullName,
            Email = request.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            Role = ERole.Admin,
            Sexo = request.Sexo
        };

        var tokens = GenerateTokens(customers);
        customers.RefreshToken = tokens.RefreshToken;
        customers.RefreshTokenExpiry = DateTime.UtcNow.AddDays(_config.GetValue<int>("Jwt:RefreshTokenDays"));
        
        await _repo.AddAsync(customers);
        await _unitOfWork.CompleteAsync();

        return tokens;
    }

    private AdminResponse GenerateTokens(Customer c)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var claims = new[] {
            new Claim(JwtRegisteredClaimNames.Sub, c.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };
        var token = new JwtSecurityToken(_config["Jwt:Issuer"], _config["Jwt:Audience"], claims, expires: DateTime.UtcNow.AddMinutes(15), signingCredentials: creds);

        return new AdminResponse(new JwtSecurityTokenHandler().WriteToken(token), Guid.NewGuid().ToString("N"), c.Id);
    }

}