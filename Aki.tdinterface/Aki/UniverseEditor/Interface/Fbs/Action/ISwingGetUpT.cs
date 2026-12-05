namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISwingGetUpT
{
	public ELeisureInteract Type { get; set; }

	public ISwingGetUpT()
	{
		Type = ELeisureInteract.CustomSkill;
	}
}
