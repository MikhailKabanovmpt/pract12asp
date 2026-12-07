using AutoMapper;
using OnlineStoreApi.Common;
using OnlineStoreApi.Dtos;
using OnlineStoreApi.Models;
using OnlineStoreApi.Repositories;

namespace OnlineStoreApi.Services;

public class ReservationService : IReservationService
{
    private readonly IReservationRepository _reservations;
    private readonly IProductRepository _products;
    private readonly IUserRepository _users;
    private readonly IMapper _mapper;

    public ReservationService(
        IReservationRepository reservations,
        IProductRepository products,
        IUserRepository users,
        IMapper mapper)
    {
        _reservations = reservations;
        _products = products;
        _users = users;
        _mapper = mapper;
    }

    public async Task<PagedResult<ReservationDto>> GetPageAsync(int page, int pageSize)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;
        if (pageSize > 100) pageSize = 100;

        var items = await _reservations.GetPageAsync(page, pageSize);
        var total = await _reservations.CountAsync();

        return new PagedResult<ReservationDto>(_mapper.Map<List<ReservationDto>>(items), total);
    }

    public async Task<ServiceResult<ReservationDto>> GetByIdAsync(int id)
    {
        var reservation = await _reservations.GetByIdAsync(id);
        if (reservation == null)
        {
            return ServiceResult<ReservationDto>.Fail(ServiceResult.NotFound());
        }

        return ServiceResult<ReservationDto>.Success(_mapper.Map<ReservationDto>(reservation));
    }

    public async Task<ServiceResult<ReservationDto>> ReserveAsync(CreateReservationDto dto)
    {
        if (!await _users.ExistsAsync(dto.UserId))
        {
            return Fail(ServiceResult.Invalid($"Пользователь с Id = {dto.UserId} не существует."));
        }

        var product = await _products.GetByIdAsync(dto.ProductId);
        if (product == null)
        {
            return Fail(ServiceResult.Invalid($"Товар с Id = {dto.ProductId} не существует."));
        }

        if (product.Stock < dto.Quantity)
        {
            return Fail(ServiceResult.Conflict(
                $"Недостаточно товара «{product.Name}» на складе: доступно {product.Stock}, запрошено {dto.Quantity}."));
        }

       
        product.Stock -= dto.Quantity;

      
        var reservation = _mapper.Map<Reservation>(dto);
        reservation.ReservedAt = DateTime.UtcNow;
        reservation.Product = product;
        _reservations.Add(reservation);

        try
        {
            
            await _reservations.SaveChangesAsync();
        }
        catch (DataConflictException)
        {
            
            return Fail(ServiceResult.Conflict("Остаток товара изменился во время операции. Повторите запрос."));
        }

        return ServiceResult<ReservationDto>.Success(_mapper.Map<ReservationDto>(reservation));
    }

    public async Task<ServiceResult<ReservationDto>> ReleaseAsync(int id)
    {
        var reservation = await _reservations.GetActiveByIdAsync(id);
        if (reservation == null)
        {
            return Fail(ServiceResult.NotFound($"Активный резерв с Id = {id} не найден."));
        }

        
        reservation.Product.Stock += reservation.Quantity;
        reservation.ReleasedAt = DateTime.UtcNow;

        try
        {
            await _reservations.SaveChangesAsync();
        }
        catch (DataConflictException)
        {
            return Fail(ServiceResult.Conflict("Данные изменились во время операции. Повторите запрос."));
        }

        return ServiceResult<ReservationDto>.Success(_mapper.Map<ReservationDto>(reservation));
    }

    private static ServiceResult<ReservationDto> Fail(ServiceResult failure) => ServiceResult<ReservationDto>.Fail(failure);
}
