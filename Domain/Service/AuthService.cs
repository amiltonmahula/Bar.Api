using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;

public class AuthService : IAuthService
{
    private readonly ICustomerRepository _repo;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IConfiguration _config;
             
    public AuthService(ICustomerRepository repo, IUnitOfWork unitOfWork, IConfiguration config)
    {
        _repo = repo;
        _unitOfWork = unitOfWork;
        _config = config;
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var customer =  await _repo.GetByEmailAsync(request.Email.Trim().ToLower());
        if(customer is null ||!BCrypt.Net.BCrypt.Verify(request.Password, customer.PasswordHash))
            throw new UnauthorizedAccessException("Credenciais inválidas");
        if(!customer.IsActive) throw new Exception("Conta bloqueada");

        var tokens = GenerateTokens(customer);
        customer.RefreshToken = tokens.RefreshToken;
        customer.RefreshTokenExpiry = DateTime.UtcNow.AddDays(30);
        _repo.Update(customer);
        await _unitOfWork.CompleteAsync();
        return tokens;
    }

    public async Task<AuthResponse> RefreshAsync(string refreshToken)
    {
        var customer = await _repo.GetByRefreshTokenAsync(refreshToken);
        if(customer == null || customer.RefreshTokenExpiry < DateTime.UtcNow) 
        throw new UnauthorizedAccessException("Refresh inválido");

        var tokens = GenerateTokens(customer);
        customer.RefreshToken = tokens.RefreshToken;
        customer.RefreshTokenExpiry = DateTime.UtcNow.AddDays(15);
        
        await _unitOfWork.CompleteAsync();
        
        return tokens;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        // Validação que não pode faltar
        if(await _repo.GetByEmailAsync(request.Email) is not null) throw new Exception("Email já cadastrado");
       
        var customer = new Customer
        {
            Id = Guid.NewGuid(),
            FullName = request.FullName,
            Email = request.Email.Trim().ToLower(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            Role = ERole.Cliente,
            Sexo = request.Sexo
        };
        

        var tokens = GenerateTokens(customer);
        customer.RefreshToken = tokens.RefreshToken;
        customer.RefreshTokenExpiry = DateTime.UtcNow.AddDays(_config.GetValue<int>("Jwt:RefreshTokenDays"));

        await _repo.AddAsync(customer);
        await _unitOfWork.CompleteAsync();

        return tokens;
    }

    // Faz a geração dos Tokens por meio de um metódo privado, e retorna um AuthResponse
    private AuthResponse GenerateTokens(Customer c)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var claims = new[] {
            new Claim(JwtRegisteredClaimNames.Sub, c.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };
        var token = new JwtSecurityToken(_config["Jwt:Issuer"], _config["Jwt:Audience"], claims, expires: DateTime.UtcNow.AddMinutes(15), signingCredentials: creds);

        return new AuthResponse(new JwtSecurityTokenHandler().WriteToken(token), Guid.NewGuid().ToString("N"), c.Id);
    }

}