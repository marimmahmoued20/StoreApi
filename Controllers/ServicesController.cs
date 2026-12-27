using Microsoft.AspNetCore.Mvc;
using StoreApi.DTOs;
using StoreApi.Services;

namespace StoreApi.Controllers;

[ApiController]
[Route("api/services")]
public class ServicesController(IServiceService service) : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<ServiceDto>> GetAll() => Ok(service.GetAll());

    [HttpGet("{id:int}")]
    public ActionResult<ServiceDto> GetById(int id) =>
        service.GetById(id) is { } item ? Ok(item) : NotFound();

    [HttpPost]
    public ActionResult<ServiceDto> Create(ServiceRequestDto dto)
    {
        var created = service.Create(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, ServiceRequestDto dto)
    {
        return service.Update(id, dto) ? NoContent() : NotFound();
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id) => service.Delete(id) ? NoContent() : NotFound();
}
