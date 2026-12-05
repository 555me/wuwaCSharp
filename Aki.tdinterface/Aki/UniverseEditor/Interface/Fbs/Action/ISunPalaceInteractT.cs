namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISunPalaceInteractT
{
	public ELeisureInteract Type { get; set; }

	public ISunPalaceInteractT()
	{
		Type = ELeisureInteract.CustomSkill;
	}
}
