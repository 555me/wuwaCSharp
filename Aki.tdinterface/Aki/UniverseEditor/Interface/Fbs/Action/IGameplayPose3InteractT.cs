namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IGameplayPose3InteractT
{
	public ELeisureInteract Type { get; set; }

	public IGameplayPose3InteractT()
	{
		Type = ELeisureInteract.CustomSkill;
	}
}
