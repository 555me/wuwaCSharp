namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILandSlideInteractT
{
	public ELeisureInteract Type { get; set; }

	public ILandSlideInteractT()
	{
		Type = ELeisureInteract.CustomSkill;
	}
}
