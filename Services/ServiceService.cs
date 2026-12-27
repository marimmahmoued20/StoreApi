using StoreApi.Data;
using StoreApi.DTOs;
using StoreApi.Models;

namespace StoreApi.Services;

public class ServiceService(IRepository<Service> repository) : IServiceService
{
    public IEnumerable<ServiceDto> GetAll() => repository.GetAll().Select(ToDto);

    public ServiceDto? GetById(int id) => repository.GetById(id) is { } x ? ToDto(x) : null;

    public ServiceDto Create(ServiceRequestDto dto)
    {
        var entity = repository.Add(new Service { Name = dto.Name, Description = dto.Description, Price = dto.Price });
        return ToDto(entity);
    }

    public bool Update(int id, ServiceRequestDto dto)
    {
        var entity = repository.GetById(id);
        if (entity is null) return false;
        entity.Name = dto.Name;
        entity.Description = dto.Description;
        entity.Price = dto.Price;
        return true;
    }

    public bool Delete(int id) => repository.Delete(id);

    private static ServiceDto ToDto(Service x) => new() { Id = x.Id, Name = x.Name, Description = x.Description, Price = x.Price };
}
