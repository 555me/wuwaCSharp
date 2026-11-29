namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IClientFollowShooterResetToPlayerT
{
	public EClientFollowShooterLeisureInteractType Type { get; set; }

	public IClientFollowShooterResetToPlayerT()
	{
		Type = EClientFollowShooterLeisureInteractType.PlayAnimation;
	}
}
