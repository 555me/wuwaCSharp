namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFollowShooterResetToPlayerT
{
	public EFollowShooterLeisureInteractType Type { get; set; }

	public IFollowShooterResetToPlayerT()
	{
		Type = EFollowShooterLeisureInteractType.ResetToPlayer;
	}
}
