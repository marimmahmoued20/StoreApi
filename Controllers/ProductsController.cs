using Microsoft.AspNetCore.Mvc;
using StoreApi.DTOs;
using StoreApi.Services;

namespace StoreApi.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController(IProductService service) : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<ProductDto>> GetAll() => Ok(service.GetAll());

    [HttpGet("{id:int}")]
    public ActionResult<ProductDto> GetById(int id) =>
        service.GetById(id) is { } item ? Ok(item) : NotFound();

    [HttpPost]
    public ActionResult<ProductDto> Create(ProductRequestDto dto)
    {
        var created = service.Create(dto);
        if (created is null) return BadRequest("Category does not exist.");
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, ProductRequestDto dto)
    {
        return service.Update(id, dto) switch
        {
            UpdateResult.NotFound => NotFound(),
            UpdateResult.InvalidCategory => BadRequest("Category does not exist."),
            _ => NoContent()
        };
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id) => service.Delete(id) ? NoContent() : NotFound();
}
