namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IGlideT
{
	public ELeisureInteract Type { get; set; }

	public IGlideT()
	{
		Type = ELeisureInteract.CustomSkill;
	}
}
