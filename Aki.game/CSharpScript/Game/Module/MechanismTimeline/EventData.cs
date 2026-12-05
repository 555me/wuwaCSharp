namespace CSharpScript.Game.Module.MechanismTimeline;

public class EventData : IEventData
{
	public required string EventName { get; set; }

	public required string EventType { get; set; }

	public bool IsAnimNotifyState { get; set; }

	public int StartFrame { get; set; }

	public int EndFrame { get; set; }

	public int RowIndex { get; set; }
}
