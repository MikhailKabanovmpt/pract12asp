using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineStoreApi.Auth;
using OnlineStoreApi.Dtos;
using OnlineStoreApi.Services;

namespace OnlineStoreApi.Controllers;


[ApiController]
[ApiVersionNeutral]
[Route("api/reservations")]
[Authorize]
public class ReservationsController : ApiControllerBase
{
    private readonly IReservationService _service;
    private readonly IAuthorizationService _authorization;

    public ReservationsController(IReservationService service, IAuthorizationService authorization)
    {
        _service = service;
        _authorization = authorization;
    }

    private async Task<bool> CanAccessAsync(int ownerId)
    {
        var result = await _authorization.AuthorizeAsync(User, new ResourceOwner(ownerId), AuthPolicies.OwnerOrAdmin);
        return result.Succeeded;
    }

    [HttpGet]
    [Authorize(Policy = AuthPolicies.AdminOnly)]
    public async Task<ActionResult<List<ReservationDto>>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var result = await _service.GetPageAsync(page, pageSize);
        Response.Headers["X-Total-Count"] = result.TotalCount.ToString();
        return Ok(result.Items);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ReservationDto>> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);
        if (!result.IsSuccess)
        {
            return Failure(result);
        }

        if (!await CanAccessAsync(result.Value!.UserId))
        {
            return Forbid();
        }

        return Ok(result.Value);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ReservationDto>> Reserve(CreateReservationDto dto)
    {
        if (!await CanAccessAsync(dto.UserId))
        {
            return Forbid();
        }

        var result = await _service.ReserveAsync(dto);
        if (!result.IsSuccess)
        {
            return Failure(result);
        }

        return CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value);
    }

    [HttpPost("{id:int}/release")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ReservationDto>> Release(int id)
    {
        var existing = await _service.GetByIdAsync(id);
        if (!existing.IsSuccess)
        {
            return Failure(existing);
        }

        if (!await CanAccessAsync(existing.Value!.UserId))
        {
            return Forbid();
        }

        var result = await _service.ReleaseAsync(id);
        return result.IsSuccess ? Ok(result.Value) : Failure(result);
    }
}
