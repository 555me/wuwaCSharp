namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckClientEventT
{
	public ECondition Type { get; set; }

	public string EventName { get; set; }

	public ISelfClientEventT ListenerTarget { get; set; }

	public ICheckClientEventT()
	{
		Type = ECondition.CompareVar;
		EventName = null;
		ListenerTarget = null;
	}
}
