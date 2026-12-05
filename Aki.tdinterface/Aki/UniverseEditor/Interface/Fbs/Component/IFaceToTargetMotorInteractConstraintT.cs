using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFaceToTargetMotorInteractConstraintT
{
	public EMotorInteractConstraintType Type { get; set; }

	public TTargetEntityUnion Target { get; set; }

	public float Angle { get; set; }

	public IFaceToTargetMotorInteractConstraintT()
	{
		Type = EMotorInteractConstraintType.FaceToTarget;
		Target = null;
		Angle = 0f;
	}
}
