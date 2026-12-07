using System.ComponentModel.DataAnnotations;

namespace OnlineStoreApi.Dtos;

public class CreateCartDto
{
    [Range(1, int.MaxValue)]
    public int UserId { get; set; }
}
