namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICustomAlertValueChangeSpeedT
{
	public EValueChangeType Type { get; set; }

	public float CustomValue { get; set; }

	public ICustomAlertValueChangeSpeedT()
	{
		Type = EValueChangeType.AddOrSub;
		CustomValue = 0f;
	}
}
