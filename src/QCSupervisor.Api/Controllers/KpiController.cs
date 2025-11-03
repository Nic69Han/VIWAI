using Microsoft.AspNetCore.Mvc;
using QCSupervisor.Application.Dtos;

namespace QCSupervisor.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class KpiController : ControllerBase
{
    // In a real application, we would inject a service that holds the latest KPI state.
    // For this MVP, the state is primarily pushed via SignalR, so this is a placeholder.
    [HttpGet("current")]
    public ActionResult<KpiDto> GetCurrentKpis()
    {
        // This endpoint would return the latest KPI data.
        // For now, we return a sample object as the live data is on SignalR.
        return Ok(new KpiDto
        {
            InspectionsPerMinute = 0,
            TotalInspected = 0,
            TotalAccepted = 0,
            TotalRejected = 0,
            RejectionRate = 0
        });
    }
}
