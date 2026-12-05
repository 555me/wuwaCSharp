namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILeisureInteractTypeT
{
	public ELeisureInteract Type { get; set; }

	public ILeisureInteractTypeT()
	{
		Type = ELeisureInteract.CustomSkill;
	}
}
