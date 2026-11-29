namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IAddOrSubAlertValueChangeSpeedT
{
	public EValueChangeType Type { get; set; }

	public float DeltaValue { get; set; }

	public IAddOrSubAlertValueChangeSpeedT()
	{
		Type = EValueChangeType.AddOrSub;
		DeltaValue = 0f;
	}
}
