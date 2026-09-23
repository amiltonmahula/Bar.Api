public interface ICategoryService
{
    Task<IEnumerable<Category>> ListAsync();

    Task SaveAsync(Category category);

    Task<Category> Update(int id, Category category);

    Task<Category> DeleteAsync(int id);
}