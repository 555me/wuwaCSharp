namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IGameplayPose2InteractT
{
	public ELeisureInteract Type { get; set; }

	public IGameplayPose2InteractT()
	{
		Type = ELeisureInteract.CustomSkill;
	}
}
