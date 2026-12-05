namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IAddOrSubAlertValueT
{
	public EValueChangeType Type { get; set; }

	public float DeltaValue { get; set; }

	public IAddOrSubAlertValueT()
	{
		Type = EValueChangeType.AddOrSub;
		DeltaValue = 0f;
	}
}
