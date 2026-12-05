namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IMotorInteractConstraintTypeT
{
	public EMotorInteractConstraintType Type { get; set; }

	public IMotorInteractConstraintTypeT()
	{
		Type = EMotorInteractConstraintType.FaceToTarget;
	}
}
