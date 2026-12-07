using Microsoft.EntityFrameworkCore;
using OnlineStoreApi.Data;
using OnlineStoreApi.Models;

namespace OnlineStoreApi.Repositories;

public class ReservationRepository : Repository<Reservation>, IReservationRepository
{
    public ReservationRepository(OnlineStoreApiContext context) : base(context)
    {
    }

    protected override IQueryable<Reservation> Query() => Set.Include(r => r.Product);

    public Task<Reservation?> GetActiveByIdAsync(int id)
        => Query().FirstOrDefaultAsync(r => r.Id == id && r.ReleasedAt == null);
}
