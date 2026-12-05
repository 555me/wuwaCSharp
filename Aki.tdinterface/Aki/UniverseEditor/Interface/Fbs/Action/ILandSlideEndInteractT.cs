namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILandSlideEndInteractT
{
	public ELeisureInteract Type { get; set; }

	public ILandSlideEndInteractT()
	{
		Type = ELeisureInteract.CustomSkill;
	}
}
