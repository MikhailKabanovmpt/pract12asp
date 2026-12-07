namespace OnlineStoreApi.Auth;


public interface IOwnedResource
{
    int OwnerId { get; }
}


public sealed record ResourceOwner(int OwnerId) : IOwnedResource;
