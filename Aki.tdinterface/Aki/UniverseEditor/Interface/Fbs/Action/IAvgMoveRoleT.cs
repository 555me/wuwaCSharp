namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IAvgMoveRoleT
{
	public int RoleId { get; set; }

	public EAvgRoleAnimationType AnimationType { get; set; }

	public bool IsAnimationLoop { get; set; }

	public EAvgRolePosition TargetPosition { get; set; }

	public IEaseDataT EaseCurve { get; set; }

	public byte NullMask { get; set; }

	public IAvgMoveRoleT()
	{
		RoleId = 0;
		AnimationType = EAvgRoleAnimationType.Idle;
		IsAnimationLoop = false;
		TargetPosition = EAvgRolePosition.Center;
		EaseCurve = null;
		NullMask = 0;
	}
}
