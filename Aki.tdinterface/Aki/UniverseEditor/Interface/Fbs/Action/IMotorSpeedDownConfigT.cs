namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMotorSpeedDownConfigT
{
	public EMotorParamsChangeType Type { get; set; }

	public EMotorSpeedDownConfig SpeedDownTagId { get; set; }

	public IMotorSpeedDownConfigT()
	{
		Type = EMotorParamsChangeType.SpeedUp;
		SpeedDownTagId = EMotorSpeedDownConfig.None;
	}
}
