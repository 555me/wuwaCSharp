namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDisableInRangeMotorRadioOperationT
{
	public EMotorRadioOperationType Type { get; set; }

	public string RangeKey { get; set; }

	public TMotorRadioDisableRangeUnion DisableRangeType { get; set; }

	public IDisableInRangeMotorRadioOperationT()
	{
		Type = EMotorRadioOperationType.EnableAll;
		RangeKey = null;
		DisableRangeType = null;
	}
}
