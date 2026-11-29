namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFoxPutDownT
{
	public ELeisureInteract Type { get; set; }

	public IFoxPutDownT()
	{
		Type = ELeisureInteract.CustomSkill;
	}
}
