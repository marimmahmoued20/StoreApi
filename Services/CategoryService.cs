using StoreApi.Data;
using StoreApi.DTOs;
using StoreApi.Models;

namespace StoreApi.Services;

public class CategoryService(IRepository<Category> repository, IRepository<Product> products) : ICategoryService
{
    public IEnumerable<CategoryDto> GetAll() => repository.GetAll().Select(ToDto);

    public CategoryDto? GetById(int id) => repository.GetById(id) is { } x ? ToDto(x) : null;

    public CategoryDto Create(CategoryRequestDto dto)
    {
        var entity = repository.Add(new Category { Name = dto.Name, Description = dto.Description });
        return ToDto(entity);
    }

    public bool Update(int id, CategoryRequestDto dto)
    {
        var entity = repository.GetById(id);
        if (entity is null) return false;
        entity.Name = dto.Name;
        entity.Description = dto.Description;
        return true;
    }

    public DeleteResult Delete(int id)
    {
        if (products.GetAll().Any(p => p.CategoryId == id)) return DeleteResult.InUse;
        return repository.Delete(id) ? DeleteResult.Success : DeleteResult.NotFound;
    }

    private static CategoryDto ToDto(Category x) => new() { Id = x.Id, Name = x.Name, Description = x.Description };
}
