using OnlineStoreApi.Models;

namespace OnlineStoreApi.Repositories;

public interface IReservationRepository : IRepository<Reservation>
{
   
    Task<Reservation?> GetActiveByIdAsync(int id);
}
