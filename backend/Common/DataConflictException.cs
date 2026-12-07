namespace OnlineStoreApi.Common;


public class DataConflictException : Exception
{
    public DataConflictException(string message, Exception inner) : base(message, inner)
    {
    }
}
