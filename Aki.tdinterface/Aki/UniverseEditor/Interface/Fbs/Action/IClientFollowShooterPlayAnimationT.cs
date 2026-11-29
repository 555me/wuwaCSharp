namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IClientFollowShooterPlayAnimationT
{
	public EClientFollowShooterLeisureInteractType Type { get; set; }

	public string Montage { get; set; }

	public IClientFollowShooterPlayAnimationT()
	{
		Type = EClientFollowShooterLeisureInteractType.PlayAnimation;
		Montage = null;
	}
}
