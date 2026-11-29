using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Component;

public class IFaceToTargetMotorInteractConstraint_SetValue
{
	public EMotorInteractConstraintType Type;

	public ITargetEntityType Target;

	public float Angle;
}
