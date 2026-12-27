using StoreApi.DTOs;

namespace StoreApi.Services;

public interface IServiceService
{
    IEnumerable<ServiceDto> GetAll();
    ServiceDto? GetById(int id);
    ServiceDto Create(ServiceRequestDto dto);
    bool Update(int id, ServiceRequestDto dto);
    bool Delete(int id);
}
