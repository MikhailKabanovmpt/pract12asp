using OnlineStoreApi.Common;
using OnlineStoreApi.Dtos;

namespace OnlineStoreApi.Services;

public interface IReservationService
{
    Task<PagedResult<ReservationDto>> GetPageAsync(int page, int pageSize);
    Task<ServiceResult<ReservationDto>> GetByIdAsync(int id);

  
    Task<ServiceResult<ReservationDto>> ReserveAsync(CreateReservationDto dto);

   
    Task<ServiceResult<ReservationDto>> ReleaseAsync(int id);
}
