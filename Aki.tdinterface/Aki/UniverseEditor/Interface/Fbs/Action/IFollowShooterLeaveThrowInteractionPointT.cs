namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFollowShooterLeaveThrowInteractionPointT
{
	public EFollowShooterLeisureInteractType Type { get; set; }

	public IFollowShooterLeaveThrowInteractionPointT()
	{
		Type = EFollowShooterLeisureInteractType.ResetToPlayer;
	}
}
