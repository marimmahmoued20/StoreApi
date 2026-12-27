using StoreApi.DTOs;

namespace StoreApi.Services;

public interface ICategoryService
{
    IEnumerable<CategoryDto> GetAll();
    CategoryDto? GetById(int id);
    CategoryDto Create(CategoryRequestDto dto);
    bool Update(int id, CategoryRequestDto dto);
    DeleteResult Delete(int id);
}
