namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IEventTypeConfigT
{
	public ECommonEventType Type { get; set; }

	public IEventTypeConfigT()
	{
		Type = ECommonEventType.VarValueChange;
	}
}
