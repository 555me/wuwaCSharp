namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMotorSpeedUpConfigT
{
	public EMotorParamsChangeType Type { get; set; }

	public EMotorSpeedUpConfigTag SpeedUpTagId { get; set; }

	public IMotorSpeedUpConfigT()
	{
		Type = EMotorParamsChangeType.SpeedUp;
		SpeedUpTagId = EMotorSpeedUpConfigTag.None;
	}
}
