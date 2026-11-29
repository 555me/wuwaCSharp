namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFollowShooterLeisureInteractTypeT
{
	public EFollowShooterLeisureInteractType Type { get; set; }

	public IFollowShooterLeisureInteractTypeT()
	{
		Type = EFollowShooterLeisureInteractType.ResetToPlayer;
	}
}
