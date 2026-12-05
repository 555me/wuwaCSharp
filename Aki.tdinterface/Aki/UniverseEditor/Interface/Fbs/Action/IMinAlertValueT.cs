namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMinAlertValueT
{
	public EValueChangeType Type { get; set; }

	public IMinAlertValueT()
	{
		Type = EValueChangeType.AddOrSub;
	}
}
