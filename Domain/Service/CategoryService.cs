public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CategoryService(ICategoryRepository categoryRepository, IUnitOfWork unitOfWork)
    {
        _categoryRepository = categoryRepository;
        _unitOfWork = unitOfWork;
    }
    public async Task<IEnumerable<Category>> ListAsync()
    {
        return await _categoryRepository.ListAsync();
    }

    public async Task SaveAsync(Category category)
    {
        await _categoryRepository.AddAsync(category);
        await _unitOfWork.CompleteAsync();
    }

    public async Task<Category> Update(int id, Category category)
    {
        var existingCategory = await _categoryRepository.FindByIdAsync(id);

        if(existingCategory == null)

        return new Category();


        existingCategory.Name = category.Name;

        try
        {
            _categoryRepository.Update(existingCategory);
            await _unitOfWork.CompleteAsync();

            return existingCategory;
        }
        catch
        {
            return new Category();
        }
    }

    public async Task<Category> DeleteAsync(int id)
    {
        var existingCategory = await _categoryRepository.FindByIdAsync(id);

        if(existingCategory == null)

        return new Category ();

        try
        {
            _categoryRepository.Remove(existingCategory);
            await _unitOfWork.CompleteAsync();

            return existingCategory;
        }
        catch
        {
            return new Category();
        }
    }
}