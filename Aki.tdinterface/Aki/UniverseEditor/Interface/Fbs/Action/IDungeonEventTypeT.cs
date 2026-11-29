namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDungeonEventTypeT
{
	public EDungeonEventType Type { get; set; }

	public IDungeonEventTypeT()
	{
		Type = EDungeonEventType.RecordTimeStamp;
	}
}
