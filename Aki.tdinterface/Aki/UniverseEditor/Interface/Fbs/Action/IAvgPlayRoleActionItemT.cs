namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IAvgPlayRoleActionItemT
{
	public EAvgPlayRoleActionType ActionType { get; set; }

	public int RoleId { get; set; }

	public EAvgRolePosition PositionConfig { get; set; }

	public EAvgRoleAnimationType AnimationType { get; set; }

	public bool IsAnimationLoop { get; set; }

	public EAvgVisualEffect VisualEffect { get; set; }

	public byte NullMask { get; set; }

	public IAvgPlayRoleActionItemT()
	{
		ActionType = EAvgPlayRoleActionType.Enter;
		RoleId = 0;
		PositionConfig = EAvgRolePosition.Center;
		AnimationType = EAvgRoleAnimationType.Idle;
		IsAnimationLoop = false;
		VisualEffect = EAvgVisualEffect.Default;
		NullMask = 0;
	}
}
