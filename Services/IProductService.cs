using StoreApi.DTOs;

namespace StoreApi.Services;

public interface IProductService
{
    IEnumerable<ProductDto> GetAll();
    ProductDto? GetById(int id);
    ProductDto? Create(ProductRequestDto dto);
    UpdateResult Update(int id, ProductRequestDto dto);
    bool Delete(int id);
}
