namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IAlertValueSpeedChangeTypeT
{
	public EValueChangeType Type { get; set; }

	public IAlertValueSpeedChangeTypeT()
	{
		Type = EValueChangeType.AddOrSub;
	}
}
