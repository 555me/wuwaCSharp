namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IGameplayPose1InteractT
{
	public ELeisureInteract Type { get; set; }

	public IGameplayPose1InteractT()
	{
		Type = ELeisureInteract.CustomSkill;
	}
}
