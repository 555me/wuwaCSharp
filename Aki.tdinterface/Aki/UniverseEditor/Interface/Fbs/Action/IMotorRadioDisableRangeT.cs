namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMotorRadioDisableRangeT
{
	public EMotorRadioDisableRangeType Type { get; set; }

	public IMotorRadioDisableRangeT()
	{
		Type = EMotorRadioDisableRangeType.ByAreaId;
	}
}
