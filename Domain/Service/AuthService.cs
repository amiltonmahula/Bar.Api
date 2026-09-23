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
        //await _repo.GetByPhoneAsync(request.PhoneOrEmail)??
        var customer =  await _repo.GetByEmailAsync(request.PhoneOrEmail);
        if(customer == null ||!BCrypt.Net.BCrypt.Verify(request.Password, customer.PasswordHash))
            throw new UnauthorizedAccessException("Credenciais inválidas");
        if(!customer.IsActive) throw new Exception("Conta bloqueada");

        var tokens = GenerateTokens(customer);
        customer.RefreshToken = tokens.RefreshToken;
        customer.RefreshTokenExpiry = DateTime.UtcNow.AddDays(25);
        _repo.Update(customer);
        return tokens;
    }

    public async Task<AuthResponse> RefreshAsync(string refreshToken)
    {
        var customer = await _repo.GetByRefreshTokenAsync(refreshToken);
        if(customer == null || customer.RefreshTokenExpiry < DateTime.UtcNow) throw new UnauthorizedAccessException("Refresh inválido");

        var tokens = GenerateTokens(customer);
        customer.RefreshToken = tokens.RefreshToken;
        customer.RefreshTokenExpiry = DateTime.UtcNow.AddDays(15);
        
        return tokens;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        // Validações que não podem faltar
        //if(await _repo.GetByPhoneAsync(req.PhoneNumber)!= null) throw new Exception("Telefone já cadastrado");
        if(request.BirthDate.AddYears(18) > DateTime.Today) throw new Exception("Precisa ser maior de 18 anos");

        var customer = new Customer
        {
            Id = Guid.NewGuid(),
            FullName = request.FullName,
            PhoneNumber = request.PhoneNumber,
            BirthDate = request.BirthDate,
            // Usando Bcrypt para que não seja posivel ver a passe no banco  
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password), 
            IsActive = true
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