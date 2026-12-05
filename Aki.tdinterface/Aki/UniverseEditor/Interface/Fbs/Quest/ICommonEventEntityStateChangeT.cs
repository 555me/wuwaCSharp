namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ICommonEventEntityStateChangeT
{
	public ECommonEventType Type { get; set; }

	public int EntityId { get; set; }

	public ICommonEventEntityStateChangeT()
	{
		Type = ECommonEventType.VarValueChange;
		EntityId = 0;
	}
}
