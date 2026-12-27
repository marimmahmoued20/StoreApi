using StoreApi.Data;
using StoreApi.DTOs;
using StoreApi.Models;

namespace StoreApi.Services;

public class ProductService(IRepository<Product> repository, IRepository<Category> categories) : IProductService
{
    public IEnumerable<ProductDto> GetAll() => repository.GetAll().Select(ToDto);

    public ProductDto? GetById(int id) => repository.GetById(id) is { } x ? ToDto(x) : null;

    public ProductDto? Create(ProductRequestDto dto)
    {
        if (categories.GetById(dto.CategoryId) is null) return null;
        var entity = repository.Add(new Product { Name = dto.Name, Price = dto.Price, CategoryId = dto.CategoryId });
        return ToDto(entity);
    }

    public UpdateResult Update(int id, ProductRequestDto dto)
    {
        var entity = repository.GetById(id);
        if (entity is null) return UpdateResult.NotFound;
        if (categories.GetById(dto.CategoryId) is null) return UpdateResult.InvalidCategory;
        entity.Name = dto.Name;
        entity.Price = dto.Price;
        entity.CategoryId = dto.CategoryId;
        return UpdateResult.Success;
    }

    public bool Delete(int id) => repository.Delete(id);

    private static ProductDto ToDto(Product x) => new() { Id = x.Id, Name = x.Name, Price = x.Price, CategoryId = x.CategoryId };
}
