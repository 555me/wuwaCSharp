namespace CSharpScript.Game.Module.MechanismTimeline;

public interface IEventData
{
	string EventName { get; set; }

	string EventType { get; set; }

	bool IsAnimNotifyState { get; set; }

	int StartFrame { get; set; }

	int EndFrame { get; set; }

	int RowIndex { get; set; }
}
