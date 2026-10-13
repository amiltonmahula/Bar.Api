public class ProductService : IProductService
{
    private readonly IUnitOfWork _unitOfWork; 
    private readonly IProductRepository _productRepository;
    public ProductService(IProductRepository productRepository, IUnitOfWork unitOfWork )
    {
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<ProductResponse>> GetAllAsync()
    {
        var result = await _productRepository.ListAsync();

        return result.Select(p => new ProductResponse(
            p.Id,
            p.Name,
            p.Price,
            p.CreatedAt,
            p.Photo
        ));
    }

    public async Task<ProductResponse> SaveAsync(ProductRequest product)
    {
        var products = new Product(product.Name, product.Price);

        await _productRepository.AddAsync(products);
        await _unitOfWork.CompleteAsync();

        return new ProductResponse
        (
            products.Id,
            products.Name,
            products.Price,
            products.CreatedAt,
            products.Photo
        );
    }

    public async Task<ProductResponse> Update(Guid id, ProductRequest product)
    {
        var result = _productRepository.FindByIdAsync(id);
        if(result is null) throw new Exception("Produto não encontrado");
        
        var products = new Product(product.Name, product.Price)
        {
            Photo = product.Photo
        };
        _productRepository.Update(products);
        await _unitOfWork.CompleteAsync();

        return new ProductResponse
        (
            products.Id,
            products.Name,
            products.Price,
            products.CreatedAt,
            products.Photo
        );
    }
}