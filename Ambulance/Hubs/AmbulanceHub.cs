using Microsoft.AspNetCore.SignalR;

namespace Ambulance.Hubs
{
    public class AmbulanceHub : Hub
    {
        // Patient calls this after submitting a request
        public async Task SendAssignmentToDriver(int driverId, object assignmentData)
        {
            // Send to the specific driver
            await Clients.Group($"driver-{driverId}")
                         .SendAsync("ReceiveAssignment", assignmentData);
        }

        // Driver joins their personal group
        public async Task JoinDriverGroup(int driverId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"driver-{driverId}");
            Console.WriteLine($"Connection {Context.ConnectionId} joined driver-{driverId}");
        }

        // Driver updates location → send to patient
        public async Task UpdateDriverLocation(int assignId, double lat, double lng)
        {
            await Clients.Group($"tracking-{assignId}")
                         .SendAsync("ReceiveDriverLocation", lat, lng);
        }

        // Patient joins tracking group
        public async Task JoinTrackingGroup(int assignId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"tracking-{assignId}");
        }
    }
}
