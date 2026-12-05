namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetMotorSpeedTypeT
{
	public EMotorSpeedType Type { get; set; }

	public ISetMotorSpeedTypeT()
	{
		Type = EMotorSpeedType.TargetSpeed;
	}
}
