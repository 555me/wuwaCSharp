namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICustomAlertValueT
{
	public EValueChangeType Type { get; set; }

	public float CustomValue { get; set; }

	public ICustomAlertValueT()
	{
		Type = EValueChangeType.AddOrSub;
		CustomValue = 0f;
	}
}
