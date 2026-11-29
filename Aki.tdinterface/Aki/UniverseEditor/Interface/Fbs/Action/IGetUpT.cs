namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IGetUpT
{
	public ELeisureInteract Type { get; set; }

	public IGetUpT()
	{
		Type = ELeisureInteract.CustomSkill;
	}
}
