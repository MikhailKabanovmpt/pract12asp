using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineStoreApi.Auth;
using OnlineStoreApi.Dtos;
using OnlineStoreApi.Mapping;
using OnlineStoreApi.Services;

namespace OnlineStoreApi.Controllers;

[ApiController]
[Route("api/products")]
[ApiVersion("1.0")]
[ApiVersion("2.0")]
[Authorize(Policy = AuthPolicies.AdminOnly)]
public class ProductsController : CrudController<ProductDto, CreateProductDto, UpdateProductDto, PatchProductDto>
{
    private readonly IProductService _products;

    public ProductsController(IProductService service) : base(service)
    {
        _products = service;
    }

   
    [AllowAnonymous]
    [MapToApiVersion("1.0")]
    public override Task<ActionResult<List<ProductDto>>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        => base.GetAll(page, pageSize);

    
    [AllowAnonymous]
    [HttpGet]
    [MapToApiVersion("2.0")]
    [ProducesResponseType(typeof(ProductsPageV2Dto), StatusCodes.Status200OK)]
    public async Task<ActionResult<ProductsPageV2Dto>> GetAllV2([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var result = await _products.GetPageAsync(page, pageSize);
        Response.Headers["X-Total-Count"] = result.TotalCount.ToString();
        return Ok(ProductV2Mapper.ToV2Page(result.Items, page, pageSize, result.TotalCount));
    }

    
    [AllowAnonymous]
    [MapToApiVersion("1.0")]
    public override Task<ActionResult<ProductDto>> GetById(int id)
        => base.GetById(id);

    [AllowAnonymous]
    [HttpGet("{id:int}")]
    [MapToApiVersion("2.0")]
    [ProducesResponseType(typeof(ProductV2Dto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductV2Dto>> GetByIdV2(int id)
    {
        var result = await _products.GetByIdAsync(id);
        if (!result.IsSuccess)
        {
            return Failure(result);
        }

        return Ok(result.Value!.ToV2());
    }

    

    [MapToApiVersion("1.0")]
    [MapToApiVersion("2.0")]
    public override Task<ActionResult<ProductDto>> Create(CreateProductDto dto)
        => base.Create(dto);

    [MapToApiVersion("1.0")]
    [MapToApiVersion("2.0")]
    public override Task<IActionResult> Patch(int id, PatchProductDto dto)
        => base.Patch(id, dto);

    [MapToApiVersion("1.0")]
    [MapToApiVersion("2.0")]
    public override Task<IActionResult> Delete(int id)
        => base.Delete(id);

  
    [MapToApiVersion("1.0")]
    public override Task<IActionResult> Update(int id, UpdateProductDto dto)
        => base.Update(id, dto);
}
