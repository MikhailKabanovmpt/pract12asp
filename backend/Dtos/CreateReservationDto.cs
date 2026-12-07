using System.ComponentModel.DataAnnotations;

namespace OnlineStoreApi.Dtos;

public class CreateReservationDto
{
    [Range(1, int.MaxValue)]
    public int UserId { get; set; }

    [Range(1, int.MaxValue)]
    public int ProductId { get; set; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }
}
