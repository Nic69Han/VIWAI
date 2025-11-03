using Microsoft.AspNetCore.SignalR;
using QCSupervisor.Application.Dtos;

namespace QCSupervisor.Api.Hubs;

public class KpiHub : Hub
{
    // Clients can't call methods on the server in this design,
    // the server only pushes data to clients.
    // We can add methods here later for client -> server communication if needed.

    public async Task SendKpiUpdate(KpiDto kpis)
    {
        // This method is for the server to call, not the client.
        // It pushes data to all connected clients.
        if (Clients != null)
        {
            await Clients.All.SendAsync("ReceiveKpiUpdate", kpis);
        }
    }
}
