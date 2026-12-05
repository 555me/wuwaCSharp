namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITalkItemAvgRoleConfigT
{
	public EAvgVisualEffect VisualEffect { get; set; }

	public EAvgRoleAnimationType AnimationType { get; set; }

	public bool IsAnimationLoop { get; set; }

	public byte NullMask { get; set; }

	public ITalkItemAvgRoleConfigT()
	{
		VisualEffect = EAvgVisualEffect.Default;
		AnimationType = EAvgRoleAnimationType.Idle;
		IsAnimationLoop = false;
		NullMask = 0;
	}
}
