using Microsoft.AspNetCore.Mvc;

namespace SmartMess.WebAPI.Controllers.Activities;

[ApiController, Route("api/activity")]
public class ActivityController(IActivityService activity) : ControllerBase
{
    [HttpGet]
    public Task<PageDto<ActivityDto>> List([FromQuery] ActivityQuery query) => activity.ListAsync(query);
}
