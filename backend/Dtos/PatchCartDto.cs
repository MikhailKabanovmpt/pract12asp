using System.ComponentModel.DataAnnotations;

namespace OnlineStoreApi.Dtos;

public class PatchCartDto
{
    [Range(1, int.MaxValue)]
    public int? UserId { get; set; }
}
