namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetAlertValueTypeT
{
	public EValueChangeType Type { get; set; }

	public ISetAlertValueTypeT()
	{
		Type = EValueChangeType.AddOrSub;
	}
}
