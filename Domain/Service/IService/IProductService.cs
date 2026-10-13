public interface IProductService
{
    Task<IEnumerable<ProductResponse>> GetAllAsync();

    Task<ProductResponse> SaveAsync(ProductRequest product);

    Task<ProductResponse> Update(Guid id, ProductRequest product);

    //Task DeleteAsync(Guid id);
}