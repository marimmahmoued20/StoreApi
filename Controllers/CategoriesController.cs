using Microsoft.AspNetCore.Mvc;
using StoreApi.DTOs;
using StoreApi.Services;

namespace StoreApi.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoriesController(ICategoryService service) : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<CategoryDto>> GetAll() => Ok(service.GetAll());

    [HttpGet("{id:int}")]
    public ActionResult<CategoryDto> GetById(int id) =>
        service.GetById(id) is { } item ? Ok(item) : NotFound();

    [HttpPost]
    public ActionResult<CategoryDto> Create(CategoryRequestDto dto)
    {
        var created = service.Create(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, CategoryRequestDto dto)
    {
        return service.Update(id, dto) ? NoContent() : NotFound();
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id) => service.Delete(id) switch
    {
        DeleteResult.NotFound => NotFound(),
        DeleteResult.InUse => Conflict("Category has products."),
        _ => NoContent()
    };
}
