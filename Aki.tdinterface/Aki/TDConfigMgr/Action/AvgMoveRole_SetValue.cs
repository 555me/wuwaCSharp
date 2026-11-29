namespace Aki.TDConfigMgr.Action;

public class AvgMoveRole_SetValue
{
	public int RoleId;

	public EAvgRoleAnimationType AnimationType;

	public bool? IsAnimationLoop;

	public EAvgRolePosition TargetPosition;

	public IEaseData EaseCurve;
}
