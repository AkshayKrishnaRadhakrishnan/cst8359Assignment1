using Microsoft.AspNetCore.SignalR;

namespace Assignment1_EventSignup.Hubs
{
	public class EventHub : Hub
	{
		public async Task JoinEventGroup(string eventId)
		{
			await Groups.AddToGroupAsync(Context.ConnectionId, $"event-{eventId}");
		}

		public async Task LeaveEventGroup(string eventId)
		{
			await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"event-{eventId}");
		}
	}
}