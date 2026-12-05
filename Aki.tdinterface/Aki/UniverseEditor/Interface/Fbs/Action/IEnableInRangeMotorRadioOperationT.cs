namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IEnableInRangeMotorRadioOperationT
{
	public EMotorRadioOperationType Type { get; set; }

	public string RangeKey { get; set; }

	public IEnableInRangeMotorRadioOperationT()
	{
		Type = EMotorRadioOperationType.EnableAll;
		RangeKey = null;
	}
}
