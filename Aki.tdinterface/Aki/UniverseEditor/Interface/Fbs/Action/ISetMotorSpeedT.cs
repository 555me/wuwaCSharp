namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetMotorSpeedT
{
	public IMotorConstraintConfigT MotorConstraint { get; set; }

	public ISetMotorSpeedTargetSpeedT SpeedConfig { get; set; }

	public ISetMotorSpeedT()
	{
		MotorConstraint = null;
		SpeedConfig = null;
	}
}
