using Microsoft.AspNetCore.Mvc;
using OnlineStoreApi.Common;

namespace OnlineStoreApi.Controllers;


public abstract class ApiControllerBase : ControllerBase
{
    protected ActionResult Failure(ServiceResult result)
    {
        switch (result.Status)
        {
            case ResultStatus.NotFound:
                return result.Error == null ? NotFound() : NotFound(result.Error);   
            case ResultStatus.Conflict:
                return Conflict(result.Error);                                       
            case ResultStatus.Unauthorized:
                return Unauthorized(result.Error);                                   
            default:
                return BadRequest(result.Error);                                     
        }
    }
}
